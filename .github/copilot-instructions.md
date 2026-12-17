# GitHub Copilot Instructions for Prison Commons (Continued)

## Mod Overview and Purpose

**Prison Commons (Continued)** is a mod for the game **RimWorld**. It is an update and continuation of Ben Lubars' original mod, enhancing the management of prison areas within the game. The primary purpose of this mod is to allow players to define any enclosed **Gather Spot** (such as tables, sculptures, or campfires) as a prison commons area. These designated areas act as part of the prison, enabling prisoners to freely enter through doors, thereby improving the overall management of prisoners within the game.

## Key Features and Systems

### Main Features

1. **Prison Commons Areas**: Players can mark any enclosed Gather Spot as a prison commons area, allowing prisoners to access it freely.
2. **Enhanced Prison Management**: By designating areas as prison commons, players can better control the behavior and movement of prisoners, reducing the likelihood of prison breaks.

### Systems Implemented

1. **Component System (`CompPrisonCommons`)**: This component is attached to Gather Spots to mark them as prison commons areas. It includes methods for managing the component's state and interactions.
2. **Harmony Patching**: The mod uses Harmony patching to modify the behavior of existing game methods, such as:
   - **`WorkGiver_Warden_TakeToBed_TryMakeJob`**: Adjusts the logic for assigning prisoners to beds.
   - **`Building_Door_PawnCanOpen`**: Modifies door-opening logic for pawns. Its doorway checks look up bed rooms without rebuilding dirty regions, avoiding region regeneration from pathfinding worker threads.
   - **`PrisonBreakUtility_InitiatePrisonBreakMtbDays`**: Adjusts the frequency of prison breaks based on the number of doors.
   - **`WorkGiver_Warden_ShouldSkip`**: Modifies the logic for skipping certain work assignments for wardens.

## Coding Patterns and Conventions

### C# Coding Conventions

1. **Namespaces**: All C# files are organized within the `PrisonCommons` namespace.
2. **Classes and Members**: Class and member names are PascalCase, following standard C# naming conventions.
3. **Modular Design**: The mod is designed in a modular fashion, with each feature implemented in its own class or file. For example:
   - **`CompPrisonCommons.cs`**: Contains the main component for managing prison commons areas.
   - **Harmony Patches**: Each patch is encapsulated in its own class, such as `Building_Door_PawnCanOpen.cs` and `WorkGiver_Warden_TakeToBed_TryMakeJob.cs`.

### XML Integration

1. **About.xml**: Contains metadata about the mod, including its name, author, and dependencies.
2. **Patches.xml**: Contains XML definitions for Harmony patches, specifying which methods to patch and the corresponding patch classes.

## Harmony Patching

### Overview

Harmony is a popular library used for patching existing methods in RimWorld mods. **Prison Commons (Continued)** utilizes Harmony to modify the behavior of various game methods, enhancing the mod's functionality.

### Key Harmony Patches

1. **`WorkGiver_Warden_TakeToBed_TryMakeJob.cs`**
   - **Patch Method**: `Postfix`
   - **Purpose**: Adjusts the logic for assigning prisoners to beds, ensuring they are appropriately placed within prison commons areas.

2. **`Building_Door_PawnCanOpen.cs`**
   - **Patch Method**: `Postfix`
   - **Purpose**: Modifies the door-opening logic for pawns, allowing prisoners to access designated prison commons areas.

3. **`PrisonBreakUtility_InitiatePrisonBreakMtbDays.cs`**
   - **Patch Method**: `Prefix`
   - **Purpose**: Adjusts the frequency of prison breaks based on the number of doors, reducing the likelihood of breakouts.

4. **`WorkGiver_Warden_ShouldSkip.cs`**
   - **Patch Method**: `Postfix`
   - **Purpose**: Modifies the logic for skipping certain work assignments for wardens, optimizing the management of prison areas.

## Suggestions for Copilot

To enhance the effectiveness of GitHub Copilot in this mod project, consider the following suggestions:

1. **Contextual Prompts**: When asking Copilot for help, provide context about the specific feature or system you are working on. For example, if you need help with a Harmony patch, specify the method you are patching and the desired behavior.

2. **Code Snippets**: Use code snippets from existing files in the mod as references. Copilot can generate similar code patterns based on these examples.

3. **Testing and Validation**: After generating code with Copilot, thoroughly test the code to ensure it behaves as expected. Harmony patches, in particular, can have significant impacts on game functionality and should be tested rigorously.

4. **Documentation**: Keep documentation up-to-date with any changes or new features introduced by Copilot. This will help maintain clarity and consistency within the mod.

5. **Community Feedback**: Engage with the RimWorld modding community for feedback on your use of Copilot. Sharing your experiences can help others learn and improve their own modding practices.

By following these guidelines, you can effectively utilize GitHub Copilot to enhance the development of **Prison Commons (Continued)** and improve your overall modding experience in RimWorld.

## Project Solution Guidelines
- Relevant mod XML files are included as Solution Items under the solution folder named XML, these can be read and modified from within the solution.
- Use these in-solution XML files as the primary files for reference and modification.
- The `.github/copilot-instructions.md` file is included in the solution under the `.github` solution folder, so it should be read/modified from within the solution instead of using paths outside the solution. Update this file once only, as it and the parent-path solution reference point to the same file in this workspace.
- When making functional changes in this mod, ensure the documented features stay in sync with implementation; use the in-solution `.github` copy as the primary file.
- In the solution is also a project called Assembly-CSharp, containing a read-only version of the decompiled game source, for reference and debugging purposes.
- For any new documentation, update this copilot-instructions.md file rather than creating separate documentation files.


## Temporary files

- Do not create temporary files, build output, test artifacts, or Copilot session
  folders inside the mod root.
- Store temporary artifacts under `%USERPROFILE%\CopilotTemp\[modname]`.
- Direct build and test output there as well, without changing project settings.
- Clean up task-specific temporary artifacts when finished.

## Hard rules (must follow)
- Do NOT run commands that modify the repo (no git commit, git apply, dotnet format) unless explicitly asked.
- Prefer minimal reads: read only the smallest code region needed (around the suspicious lines).
- Use SonarQubeMCP to query SonarQube issues and quality gates for this project before addressing SonarQube findings.
- Use RimworldMCP to inspect RimWorld logs, exceptions, loaded mods, and game definitions when relevant.
- Use ModIssuesMCP's `get_mod_issues` tool to retrieve this mod's Trello issues when requested. Pass the absolute mod root containing `About\About.xml` as `mod_path`, not the `Source` folder; if unsure, ask the user. Check the freshness metadata; cached issues may not be current.
- MCP tools may require enabling or approval in Visual Studio. Report unavailable tools or errors rather than guessing results.

