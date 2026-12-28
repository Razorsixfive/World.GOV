"""Closed v1 wire schema. The same definitions drive admission and JSON Schema export."""
import re


def require(condition):
    if not condition:
        raise ValueError("Invalid engineering evidence")


def string(pattern):
    return dict(type="string", maxLength=240, pattern="^" + pattern + "$")


def array(item, limit=128):
    return dict(type="array", items=item, maxItems=limit)


def fields(**properties):
    return dict(type="object", required=list(properties), properties=properties, additionalProperties=False)


def optional(item):
    return dict(anyOf=[item, {"type": "null"}])


def validate(rule, value):
    if "anyOf" in rule:
        if value is not None:
            validate(rule["anyOf"][0], value)
        return
    kind = rule["type"]
    if kind == "object":
        require(type(value) is dict and set(rule["required"]) <= value.keys() <= rule["properties"].keys())
        for key, sub in rule["properties"].items():
            if key in value:
                validate(sub, value[key])
    elif kind == "array":
        require(type(value) is list and len(value) <= rule["maxItems"])
        for entry in value:
            validate(rule["items"], entry)
    elif kind == "string":
        require(type(value) is str and len(value) <= rule["maxLength"] and re.fullmatch(rule["pattern"], value))
    elif kind == "integer":
        require(type(value) is int and rule["minimum"] <= value <= rule["maximum"])
    else:
        require(kind == "boolean" and type(value) is bool)


number = dict(type="integer", minimum=0, maximum=2**53-1)
one = dict(type="integer", minimum=1, maximum=1)
boolean = dict(type="boolean")
version = string(r"[0-9]+(?:\.[0-9]+){1,3}")
digest = string("[a-f0-9]{64}")
sha = string("[a-f0-9]{40}")
name = string(r"[A-Za-z0-9][A-Za-z0-9_.-]{0,95}")
date = string(r"[0-9]{4}-[0-9]{2}-[0-9]{2}")
timestamp = string(r"[0-9]{4}-[0-9]{2}-[0-9]{2}T[0-9]{2}:[0-9]{2}:[0-9]{2}Z")
system = string("(?:Windows|Linux|Darwin)")
channel = string("(?:local|ci)")
suite = fields(name=name, passed=number, failed=number, skipped=number, mcp=optional(number))
identity = dict(format=one, revision=version, commit=sha, date=date, os=system, runtime=version,
                sdk=version, report=version)
verification = fields(**identity, channel=channel, warnings=number, errors=number, suites=array(suite))
benchmark = fields(**identity, profile=name, seed=number, countries=number, incidents=number,
                   relationships=optional(number), files=optional(number),
                   passes=array(fields(loadMs=optional(number), exportMs=number, bytes=number, peak=number), 8))
research = fields(format=one, commit=sha, date=date, sourceLines=number, testLines=number,
                  definitions=number, verified=number, published=number, replays=number, contracts=array(version))
source = fields(revision=version, commit=sha, dirty=boolean, fingerprint=digest)
run = fields(format=one, source=source, channel=channel, time=timestamp, os=system, sdk=version,
             runtime=optional(version), build=optional(boolean), warnings=optional(number), errors=optional(number),
             tests=optional(boolean), validation=optional(boolean), suites=array(suite))
content = fields(format=one, publicationId=digest, profile=string("(?:reference|external|pack|production|development)"),
                 selectionDigest=optional(digest), externalVersion=optional(version),
                 packs=array(string(r"[a-z0-9][a-z0-9.-]{0,63}@[0-9]+\.[0-9]+\.[0-9]+"), 16),
                 externalIncidents=number, externalSources=number, countries=number, incidents=number, sources=number, relationships=number, translations=number,
                 satire=number, developer=number, schemas=array(number))
project = fields(name=name, path=string(r"(?:src|tests)/(?:[A-Za-z0-9_-][A-Za-z0-9_.-]*/)*[A-Za-z0-9_-][A-Za-z0-9_.-]*\.csproj"),
                 lines=number, references=array(name), test=boolean)
schema = fields(format=one, source=source, measured=timestamp, projects=array(project),
                languages=array(fields(language=name, production=number, tests=number)),
                documentation=number, decisions=number, schemas=number, mcp=optional(array(number, 2)),
                manifestVersion=number, historyVersion=optional(number), content=content, research=optional(research),
                browser=optional(fields(time=timestamp, passed=boolean)), attempt=optional(run), previous=optional(run), history=array(verification, 32),
                benchmarks=array(benchmark, 16), reports=array(version, 24))


# Additive fields. A complete legacy response remains readable.
counts = dict(lines=number, covered=number, branches=number, taken=number)
coverage = fields(**counts, projects=array(fields(name=name, **counts)))
environment = fields(target=optional(name), arch=name, processors=optional(number), buildRuntime=optional(version),
                     testRuntimes=array(version, 8))
run["properties"].update(environment=environment, coverage=optional(coverage))
browser_checks = fields(engine=string("Chromium"), version=version, route=string("/engineering"),
                        locales=array(string("(?:en-US|da-DK)"), 2), sizes=array(string("[0-9]{3,4}x[0-9]{3,4}"), 24),
                        errors=number, assets=number)
schema["properties"]["browser"]["anyOf"][0]["properties"].update(checks=browser_checks)
archive = verification["properties"]
archive.update(fingerprint=digest, validation=boolean, time=timestamp)
point = fields(commit=sha, date=date, revision=version, production=number, tests=number, projects=number,
               decisions=number, schemas=number)
benchmark["properties"].update(arch=name, processors=number, fingerprint=digest)
point["properties"].update(time=timestamp, mcp=array(number, 2), incidents=number, sources=number, profile=name,
                           coverage=coverage, fingerprint=digest)
deployment = fields(repository=string("Razorsixfive/World\\.GOV"), commit=sha, publicationId=digest,
                    run=string("[1-9][0-9]{0,19}"), attempt=string("[1-9][0-9]{0,5}"),
                    environment=string("github-pages"), time=timestamp, outcome=string("(?:success|failure|cancelled)"))
# Only a reviewed receipt can supply a publication clock distinct from action completion.
deployment["properties"].update(publishedAt=timestamp)
schema["properties"].update(observations=array(point, 12), pinnedActions=number, actionReferences=number,
                            deployment=optional(deployment), pagesRun=string("[1-9][0-9]{0,19}"),
                            pagesAttempt=string("[1-9][0-9]{0,5}"))

category = string("(?:Production|Tests|Automation|Projects|Contracts|Configuration|Documentation|Historical|Simulation|Assets|Examples|Generated|Dependencies|Other)")
repository = fields(method=string("checkout-2"), shared=fields(production=number, tests=number),
                    groups=array(fields(category=category, kind=name, files=number, lines=optional(number), bytes=number)))
schema["properties"]["languages"]["items"]["properties"].update(files=number)
schema["properties"].update(repository=repository)
browser_checks["properties"].update(artifact=fields(files=number, bytes=number))

# Additive v1 fields. The manifest owns selected repositories and their digests.
schema["properties"].update(implemented=optional(version), compatibilityReport=optional(version),
                            ciRun=schema["properties"]["pagesRun"],
                            ciAttempt=schema["properties"]["pagesAttempt"])
