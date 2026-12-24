# type-beat-assets

Resources for [type!beat](https://github.com/Sparpp/type-beat), packaged as the `typebeat.Game.Resources` nuget package.

This is a modified fork of [ppy/osu-resources](https://github.com/ppy/osu-resources) (snapshot of upstream commit `d8d01c29ce0f298159aea3644b947d8b4a1882a2`), renamed from `osu.Game.Resources` to `typebeat.Game.Resources` (package ID, assembly name, namespaces, and embedded-resource manifest names). Asset content is otherwise unmodified unless noted in the commit history.

## Licence

All original resources are copyright (c) ppy Pty Ltd, licensed under [CC-BY-NC 4.0](https://creativecommons.org/licenses/by-nc/4.0/legalcode); see [the licence file](LICENCE.md). This fork is likewise non-commercial and retains that licence.

Some fonts have separate licencing; check their local licence files before distributing them. The fonts in
`Fonts/Torus`, `Fonts/Torus-Alternate` and `Fonts/Venera` are rendered from Sora and Michroma (SIL Open Font
License 1.1) by `tools/open-fonts/make_fonts.py`; they keep the old names because the game loads them by those paths.

The icons listed in `typebeat.Game.Resources/Textures/LICENCE-ICONS.txt` come from open icon sets (MIT, ISC and Apache 2.0);
that file has their sources and licences. The digits in `Textures/Gameplay/Fonts` are drawn from Michroma (SIL Open Font
License 1.1).

The shaders in `typebeat.Game.Resources/Shaders` were written for type!beat and are not osu!'s.

The text in `typebeat.Game.Resources/Localisation` was written and translated for type!beat and is not osu!'s.

The "osu!" and "ppy" branding is protected by trademark and is not covered by the licence.

## Building the package

```
dotnet pack typebeat.Game.Resources/typebeat.Game.Resources.csproj -c Release -p:Version=<yyyy.Mdd.r> -o artifacts
```

## Publishing to nuget.org

Publishing is done by GitHub Actions (`.github/workflows/deploy.yml`) with nuget.org
[Trusted Publishing](https://learn.microsoft.com/en-gb/nuget/nuget-org/trusted-publishing), so no
nuget.org API key is stored anywhere. Push a tag named for the version and the workflow packs and
publishes it:

```
git tag 2026.1025.0
git push origin 2026.1025.0
```

Then bump `typebeat.Game.Resources` in the game's `typebeat.Game/typebeat.Game.csproj` to that version.

One-time setup this relies on:

- On nuget.org (signed in as the package owner): username menu, Trusted Publishing, add a policy with
  Repository Owner `Sparpp`, Repository `typebeat-assets`, Workflow File `deploy.yml`, Environment
  `production`.
- On GitHub, in this repository's settings: an environment named `production` (add required reviewers
  to it if every release should wait for approval), and an Actions secret `NUGET_USER` holding the
  nuget.org profile name (not the email address) of the package owner.
