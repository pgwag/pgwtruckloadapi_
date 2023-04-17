## Pipeline status:

[![pipeline status](https://gitlab.lkqdev.com/object-frontier-development/pgwtruckloadapi/badges/dev/pipeline.svg)](https://gitlab.lkqdev.com/object-frontier-development/pgwtruckloadapi/-/commits/dev)


[![coverage report](https://gitlab.lkqdev.com/object-frontier-development/pgwtruckloadapi/badges/dev/coverage.svg)](https://gitlab.lkqdev.com/object-frontier-development/pgwtruckloadapi/-/commits/dev)


[![Latest Release](https://gitlab.lkqdev.com/object-frontier-development/pgwtruckloadapi/-/badges/release.svg)](https://gitlab.lkqdev.com/object-frontier-development/pgwtruckloadapi/-/releases)

## API Swagger Urls
- [https://servicesdev.lkqcorp.com/pgwtruckload/swagger/](https://servicesdev.lkqcorp.com/pgwtruckload/swagger/)

- [https://servicesqc.lkqcorp.com/pgwtruckload/swagger/](https://servicesqc.lkqcorp.com/pgwtruckload/swagger/)

- [https://services.lkqcorp.com/pgwtruckload/swagger/](https://services.lkqcorp.com/pgwtruckload/swagger/)

## Kibana log info
[Kibana Link](https://lcnaur2vapp10:5601/s/devops/app/infra#/logs?_g=()&logFilter=(expression:'',kind:kuery)&logPosition=(position:(tiebreaker:26037273,time:1591104762685),streamLive:!f))

### Logging filter:
| filter & Container ID |
| --------------------- |
| docker.container.labels.io.kubernetes.container.name: "pgwtruckloadapi-dev" |
| docker.container.labels.io.kubernetes.container.name: "pgwtruckloadapi-release" |
| docker.container.labels.io.kubernetes.container.name: "pgwtruckloadapi-prod" |

# LKQ Web API .NET Core 5.0 Template
 
Template for creating .NET Core 5.0 APIs - below are example notes/details to help your project
Template is designed for VS2019 and VSCode 1.50+ with CSharp plugin
Template has Docker built-in, so you can test your app before you send it to devops inside a container (just select docker from the drop down)

## Deployment Constraints/Considerations

This application requires .Net Core 5 and GDIPlus libraries available in the container

## Databases and Services

This application connects with Acme1 and Acme2 SQL servers

## IDP/Security

This application uses the following connection details for QC
```
ClientId: b2fa2d0f-a74a-4aec-a115-cda94f177382
Secret:   BiGxCl3d9vXPmRguJYpG
Api:      testresource
Scopes:   testread
          testwrite
```
