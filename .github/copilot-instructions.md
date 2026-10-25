# GitHub Copilot Instructions for Prison Commons (Continued) Mod

## Mod Overview and Purpose
Prison Commons (Continued) is an update to Ben Lubar's original Prison Commons mod for the RimWorld game. This mod allows players to designate any enclosed Gather Spot (such as tables, sculptures, campfires, etc.) as a prison commons area. Prison commons areas function as part of the prison, enabling prisoners to freely enter through doors.

## Key Features and Systems
- **Prison Commons Areas**: Designate enclosed Gather Spots as prison commons areas.
- **Free Prisoner Movement**: Prisoners can enter and exit designated prison commons areas through doors without restriction.
- **Compatibility**: Works with UnlimitedHugs.HugsLib for enhanced modding capabilities.
- **Harmony Patching**: Utilizes Harmony to patch core RimWorld functionalities to integrate with prison commons areas.

## Coding Patterns and Conventions
- **C# Classes**: The mod is primarily written in C# and follows the Object-Oriented Programming (OOP) paradigm.
- **XML Configuration**: XML files are used to define patches and dependencies.
- **Harmony Patches**: Postfix patches are used to modify existing RimWorld functionality.
- **Modding Best Practices**: Adheres to RimWorld modding best practices, including using Harmony for patching and HugsLib for compatibility.

## XML Integration
- **Patches.xml**: Contains Harmony patch definitions.
- **About.xml**: Contains mod metadata and dependencies, including UnlimitedHugs.HugsLib.

## Harmony Patching
- **WorkGiver_Warden_TakeToBed_TryMakeJob**: Postfix patch to modify the behavior of the `TryMakeJob` method in the `WorkGiver_Warden_TakeToBed` class.
- **WorkGiver_Warden_ShouldSkip**: Postfix patch to modify the behavior of the `ShouldSkip` method in the `WorkGiver_Warden_ShouldSkip` class.
- **Building_Door_PawnCanOpen**: Postfix patch to modify the behavior of the `PawnCanOpen` method in the `Building_Door` class.

## Suggestions for Copilot
- **XML Configuration**: When working with XML files, ensure that the structure follows RimWorld's conventions and that all required attributes are included.
- **Harmony Patches**: When creating Harmony patches, use postfix patches to modify existing methods. Ensure that the patch logic is correct and does not interfere with other mod functionalities.
- **Modding Best Practices**: Follow RimWorld's modding best practices, including using Harmony for patching and HugsLib for compatibility.
- **Code Organization**: Organize code into logical classes and methods, ensuring that each class has a single responsibility.
- **Testing**: Test the mod thoroughly in various scenarios to ensure that it functions as intended and does not cause any issues with other mods.

## Additional Resources
- [RimWorld Modding Documentation](https://rimworldwiki.com/wiki/Modding)
- [Harmony Documentation](https://github.com/pardeike/Harmony)
- [Discord Support Channel](https://discord.gg/your-discord-channel)
- [Log Uploader](https://rimworldwiki.com/wiki/Log_uploader)

By following these instructions, developers can contribute to the Prison Commons (Continued) mod and ensure that their code aligns with the mod's purpose and functionality.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- When mentioning SonarQube issues, automatically use the SonarQube MCP service to fetch and address issues instead of making inferred fixes without querying SonarQube first.
- When mentioning the rimworld log, automatically use the Rimworld MCP service to fetch the log.

