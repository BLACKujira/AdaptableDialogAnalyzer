# Adaptable Dialog Analyzer

This project extracts and generalizes the dialogue statistics logic from [SekaiTools](https://github.com/BLACKujira/SekaiTools). It must be used in the Unity Editor and requires Unity version `2022.3.62f3c1`.

![MentionCountEditor](Image/MentionCountEditor.png)

**This program lacks localization support.**

## Usage

1. Open the `Assets/Scenes/CharacterEditor.unity` scene.
2. Place the required character definitions and nickname definitions in the `Global Config` component on `SceneBase` in the scene.
3. Drag the desired features from `Assets/Windows` into the scene.
4. Add the adapter components required by each window and set the window's component references.
5. Click `Play` to run the program.

Basic workflow: first collect dialogue statistics and generate mention matrices, then manually correct them in the chapter selectors and dialogue-marking windows. Finally, save, check, and export the results through the editor or batch windows, or generate showcase videos as part of a workflow.

Because this program is split into many small functions, I cannot explain how to use every window in detail. I recommend installing [Unity MCP](https://github.com/CoplayDev/unity-mcp) and using it with an AI agent.

## Features

Only entry windows that can be dragged directly into a scene and run after configuration are listed below. Child windows for chapter selection, dialogue marking, multi-character selection, integer input, and similar tasks are opened on demand by these entry windows, so they are not listed separately. The `.prefab` extension is omitted below, and `ObsoleteB` is excluded.

### Data Collection

- `CharacterMentionCounter` — Scans loaded chapters using the character nickname definitions, counts mentions between characters, shows progress in real time, and saves the data as `.mcm` files per chapter.
- `ObjectMentionCounter` — Scans chapters with `ObjectNameDefinition`, counts each speaker's mentions of the specified object (one count per rule per line), and saves `.omcm`.
- `ObjectMentionCounterMuti` — Same as above, but retains multiple matches and their positions within the same line, saving `.omcmm` for counting by occurrence.

### Viewing and Manual Correction

- `MentionCountEditor` — Main character-mention editor. View mention totals by speaker, open child windows for chapter selection, dialogue marking, ambiguous nicknames, discrepancy checking, and similar tasks, save changes, and export matched lines and nickname definitions.
- `ObjectMentionCountEditor` — Main object-mention editor. Select a speaker to view object mention counts, open child windows for single-character, multi-character, or ambiguity handling, and save changes.
- `DialogueViewer` — Read-only chapter viewer that displays chapter lines in order as speech bubbles, useful for checking the original text.

### Batch Processing and Tools

- `GenerateMentionedCountDiff` — Compares old and new character mention data, writing count changes, added and removed matches, and the matching rules that were hit to `diff.json`.
- `GenerateMentionedCountSample` — Evenly samples lines for each "speaker → mentioned character" pair, up to `samplePerSpeaker` lines per pair, and saves one JSON file per character.
- `GenerateOMCResult` — Exports aggregated object mention results (character, mention count, number of lines) as JSON.
- `GenerateOMCMResult` — Exports aggregated multiple-object-mention results as JSON.
- `MentionedDensityCounter` — Finds lines with a high ratio of mentioned characters to line length, takes the top results after filtering, and saves them as JSON.
- `PasteMarkedUnidentifiedMentions` — Copies ambiguity-resolved markings from one dataset to another dataset for the same chapters, then saves the target data.
- `ProjectSekai_CoAppearedCounter` — For Project Sekai stories, counts every pair of characters that appear in the same scene and outputs JSON per chapter.
- `ProjectSekai_MeetCounter` — For Project Sekai stories, counts pairs of characters in consecutive dialogue turns, resetting at scene transitions, and outputs JSON per chapter.
- `ConventToSekaiToolsNCM` — Converts `.mcm` matrices into `.ncm` matrices that [SekaiTools](https://github.com/BLACKujira/SekaiTools) can read.
- `UpdateMCMChapterInfo` — Refreshes the chapter information in character mention matrices using the current chapter data and saves changed files.
- `MentionedCountMatrixMerger` — Merges all chapters' character mention matrices into one global matrix (overriding each pair's count with its total) and saves it as JSON.
- `SpineAtlasPreviewCapturer` — Switches atlas assets for Spine models that share a skeleton but use different atlases, plays a specified animation, and saves each preview as an image in a folder.

### Pixiv Data Tools

- `Pixiv_EscapedTagDetector` — Scans illust, manga, and novel responses under a tag directory, checks whether each work's tags include all target tags from the directory name, and reports works that may have escaped tags.
- `Pixiv_SearchResponseMerger` — Merges a set of search responses, sorts them, and serializes the result to a ProtoBuf file.
- `Pixiv_SearchResponseIntegrityCheck` — Checks paginated responses in each tag directory and records empty responses, errors, `lastPage` changes, decreases in `total`, and mismatches between the largest page number and file name. The log can optionally be saved.
- `Pixiv_SearchResponseIntegrityCheck 1` — An additional helper prefab for the integrity check. It actually uses `Pixiv_SearchResponseOutput` and outputs each merged artwork and novel to the Console.
- `Pixiv_SearchResponseComparator` — Compares two search response sets and outputs the artwork IDs missing from either side, along with their date ranges.
