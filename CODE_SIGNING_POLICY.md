# Code signing policy

Windows releases will be signed through the [SignPath Foundation](https://signpath.org) open source program, which
we are applying to. Until it is approved, releases remain unsigned.

## Team roles

- Committers and reviewers: [Docentes](https://github.com/orgs/tgc-utn/teams/docentes) team. Pull requests from
  other contributors are reviewed by a team member before merging.
- Approvers: [Owners](https://github.com/orgs/tgc-utn/people?query=role%3Aowner) of the organization. Every release
  is approved manually before signing.

## Build and signing process

Releases are built by GitHub Actions from the `main` branch. Third-party files included in the installer keep their
original signatures (Microsoft's Managed DirectX and DirectX setup) or remain unsigned (BulletSharp).

## Privacy policy

This program will not transfer any information to other networked systems unless specifically requested by the user
or the person installing or operating it.
