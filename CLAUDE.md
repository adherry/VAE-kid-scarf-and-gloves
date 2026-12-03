# VAE Kid Scarf and Gloves (RimWorld mod)

Own mod of the user. packageId `adherry.VAEKidScarfAndGloves`, RimWorld 1.6 and 1.7, XML only (no DLL), depends on
Biotech and Vanilla Apparel Expanded (`VanillaExpanded.VAPPE`). `origin` = GitHub (public), `gitea` = LAN mirror; push every branch
to both. The repo is SHA-256 (GitHub supports it), so the test project turns off SourceLink. Workspace rules: `~/claude/rimworld/CLAUDE.md`.

- `Patches/KidApparel.xml`: the whole mod. Body apparel with a worn graphic can't just be added here: it needs a
  `<wornGraphicPath>_Child` texture. Overhead/EyeCover headgear and apparel without a worn graphic don't.
- `workshop.md`: the Workshop description. Edit this one and regenerate `workshop.bbcode` with
  `python3 ~/claude/rimworld/tools/md2bbcode/md2bbcode.py workshop.md`.
  It doesn't mention the requirements: the Workshop page lists them as required item (VAE) and required DLC (Biotech).
  Set those by hand on the page, the game's upload doesn't send `modDependencies` to Steam.
- `Tests/`: DevTools in-game tests, 1.7 only, never loaded in normal play.
  `dotnet build -c Release Tests/VAEKidScarfAndGloves.Tests.csproj`, then
  `python3 ~/claude/rimworld/tools/rwtest/rwtest.py <this folder> --devtools` (RimWorld closed, Steam running).
