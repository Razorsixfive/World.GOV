"""Frozen G3 paired descriptive measures. Input is private rehearsal stdout only."""
from collections import Counter, defaultdict
from itertools import pairwise
import json
import re
import sys


def normalize(value):
    return " ".join(re.sub(r"ADM-[0-9A-F]+|GOV-\d+-\d+|\d+", "#", value).casefold().split())


def adjacent(groups):
    pairs = [a == b for values in groups.values() for a, b in pairwise(values)]
    return [sum(pairs), len(pairs)]


def measure(run):
    state, days = run["state"], run["days"]
    assert [d["day"] for d in days] == list(range(1, 99))
    due = {a["id"]: a for d in days for a in d["arrivals"]}
    cases = {c["id"]: c for c in state["cases"]}
    by_case, ages, outcomes = defaultdict(list), defaultdict(list), defaultdict(set)
    optional, paths, leads, counts = defaultdict(list), defaultdict(list), defaultdict(list), defaultdict(Counter)
    waits, workload, templates = {}, [], Counter()
    for day in days:
        workload.append([len(day["arrivals"]), day["admitted"], day["pending"], day["deferred"], len(day["choices"])])
        for a in day["choices"]:
            ages[a["owner"] + "/" + a["priority"]].append(a["age"])
            templates[a["template"]] += 1
            waits[a["eventId"]] = a["age"]
    for row in state["audit"]:
        by_case[row["event"]["caseId"]].append(row)
    referrals = waste = 0
    for key, item in sorted(due.items(), key=lambda p: (p[1]["day"], p[0])):
        kind = item["kind"]
        n = counts[kind]
        n["due"] += 1
        rows = by_case[key]
        n["untouched"] += not rows
        n["censored"] += not rows or any(p["caseId"] == key for p in state["pending"])
        if key not in cases:
            continue
        c = cases[key]
        n["admitted"] += 1
        n["solved"] += c["problemSolved"]
        n["overdue"] += not c["problemSolved"] and c["originalDeadline"][:10] < "2026-04-08"
        n["operations"] += len(rows)
        ops = [(r["operation"], r["status"]) for r in rows]
        choices = [o for o in ops if o[0] != "review.receipt"] if kind == "DIA/intelligence.periodic" else []
        if choices:
            optional[kind].append(choices)
        else:
            n["empty"] += 1
        if ops:
            leads[kind].append(ops[0])
        edges = [(r["event"]["sender"], r["event"]["recipient"], r["event"]["type"]) for r in rows
                 if r["event"]["depth"] and r["event"]["sender"] != r["event"]["recipient"]]
        referrals += len(edges)
        waste += len(edges) - len(set(edges))
        if edges:
            paths[kind].append([e[:2] for e in edges])
        facts = {}
        for r in rows:
            facts.update((r.get("finding") or {}).get("measures", {}))
        outcomes[kind].add((c["originalProblem"], c["problemSolved"], facts.get("Underlying service available"),
                            facts.get("Temporary access"), facts.get("Online"), facts.get("Approved scope revision"),
                            c["status"], sum(f["allocated"] for f in c["funding"])))
    reports = sorted((r for r in state["reports"] if r["approvedForPublicRelease"] and
                      cases[r["caseId"]]["approvedForPublicRelease"]), key=lambda r: (r["at"], r["id"]))
    metrics = dict(optional=adjacent(optional), paths=adjacent(paths), unchanged=adjacent(leads),
                   waste=[waste, referrals], reports=[len(state["reports"]), len(cases)],
                   operations=[len(state["audit"]), len(cases)])
    for mode in ("raw", "grouped"):
        seen, titles, bodies, stories = set(), defaultdict(list), defaultdict(list), Counter()
        for row in reports:
            key, date = row["caseId"], row["at"][:10]
            kind = due[key]["kind"]
            if mode == "grouped" and by_case[key][0]["operation"] == "review.receipt":
                if date in seen:
                    continue
                seen.add(date)
            titles[kind].append(normalize(row["title"]))
            bodies[kind].append(normalize(row["body"]))
            stories[date] += 1
        metrics[mode + "Title"] = adjacent(titles)
        metrics[mode + "Body"] = adjacent(bodies)
    totals = sum(counts.values(), Counter())
    backlog = [p + d for _, _, p, d, _ in workload]
    assert len(due) == sum(x[0] for x in workload) and set(cases) <= set(due)
    assert len(waits) == len(state["audit"]) == len(set(state["processedEvents"])) == len(state["reports"])
    return dict(metrics=metrics, counts=counts, ages={k: Counter(v) for k, v in ages.items()},
                outcomes={k: len(v) for k, v in outcomes.items()}, templates=templates,
                triggers=Counter(a["kind"] + "/" + a["cadence"] for a in due.values()),
                daily=workload, groupedStories=stories, peak=max(backlog), empty=totals["empty"],
                censored=totals["censored"], refused=Counter(r["operation"] for r in state["audit"]
                    if re.search("reject|decline|refuse|deny", r["operation"])),
                gates=dict(untouched=totals["untouched"], overdue=totals["overdue"], waste=waste,
                           oldest=max(waits.values()), publication=len(reports), backlog=backlog[-1],
                           solved=totals["solved"], required=len(due) - totals["untouched"]))


def compare(left, right):
    delta, failed = {}, []
    for key, (a, b) in left["metrics"].items():
        c, d = right["metrics"][key]
        delta[key] = (c*b - a*d)/(b*d) if b*d else None
        if key in ("paths", "operations", "waste") or not b:
            continue
        if not d or c*b > a*d or (key in ("optional", "unchanged") and a and c*b == a*d):
            failed.append(key)
    for key, value in left["gates"].items():
        delta[key] = right["gates"][key] - value
        if delta[key] * (-1 if key in ("solved", "required") else 1) > 0:
            failed.append(key)
    return dict(delta=delta, failed=failed)


if __name__ == "__main__":
    with open(sys.argv[1], encoding="utf-8-sig") as source:
        a, b = map(measure, json.load(source))
    print(json.dumps(dict(legacy=a, contextual=b, **compare(a, b)), sort_keys=True))
