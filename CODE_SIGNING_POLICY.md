# Code signing policy

Windows releases will be signed through the [SignPath Foundation](https://signpath.org) open source program, which
we are applying to. Until it is approved, releases remain unsigned.

## Team roles

- Committers and reviewers: [Docentes](https://github.com/orgs/tgc-utn/teams/docentes) team. Pull requests from
  other contributors are reviewed by a team member before merging.
- Approvers: [Owners](https://github.com/orgs/tgc-utn/people?query=role%3Aowner) of the organization. Every release
  is approved manually before signing.

## Build and signing process

Releases are built by GitHub Actions from the `main` branch. Files from other projects included in the installer are
not signed with this certificate: Microsoft's Managed DirectX and DirectX setup keep their original signatures, and
the open source libraries BulletSharp and TGC.Core remain unsigned.

## Privacy policy

This program will not transfer any information to other networked systems unless specifically requested by the user
or the person installing or operating it.
