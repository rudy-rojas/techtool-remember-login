# Remember Login for Tech Tool

A small Windows program that makes the Tech Tool login window open with your user ID, password and connectivity options already filled in. You keep using your normal Tech Tool shortcut, and you still press the login button yourself.

![Main window and settings](docs/screenshot.png)

> **Unofficial project.** It is not affiliated with, endorsed by or supported by Volvo. "Volvo" and "Tech Tool" are trademarks of their respective owners and are only used here to say what this program works with.
>
> **This repository contains no Volvo files.** You need your own licensed installation of Tech Tool to use the program and to build it. Before using it, check that your Tech Tool license and your company's rules allow it.

## Features

- Remembers the user ID, the password and the connectivity options. Every field is optional.
- Restores the original login at any time, from **Settings**.
- Available in the languages of Tech Tool.
- Makes no internet connections.

## Requirements

- Windows with .NET Framework 4 (included in Windows 10 and 11).
- Tech Tool installed. The program was tested with Tech Tool 2.8.360; other versions may work, but they have not been tested.

## Use

1. Get `Remember Login.exe` and `TechToolUser.Login.dll` from the releases of this repository, or [build them](#build), and keep them in the same folder.
2. Close Tech Tool.
3. Open `Remember Login.exe`, fill in what you want to remember and press **Save**. Windows asks for administrator permission if the Tech Tool folder needs it.
4. Open Tech Tool as usual.

After replacing the program with another version, open it and press **Save** once to update the installed DLL.

To undo everything, open **Settings** and press **Restore**. This removes the DLL and the backup, and deletes your saved user ID, password and connectivity options. To uninstall, delete the two files of the program afterwards. If you changed the language or the Tech Tool folder in **Settings**, also delete `%LOCALAPPDATA%\RememberLogin`.

## What it changes on your computer

| Where | What |
|---|---|
| `Login\TechToolUser.Login.dll`, in the Tech Tool folder | Added |
| `VolvoIt.Baf.Core.Ui.exe.config`, in the Tech Tool folder | The value of the `ExternalLoginWindow` setting. A `.backup` copy of the original file is kept until you press **Restore** |
| `%LOCALAPPDATA%\RememberLogin` | Your preferences and the settings of this program |

The programs and libraries of Tech Tool are not modified.

## Password security

The password is encrypted with Windows DPAPI for your Windows account, so other accounts and other computers cannot read it. However, anyone who can use your Windows session can open Tech Tool with the password already filled in, and programs running in your session could decrypt it. Do not save it on a shared Windows account.

## Build

Visual Studio is not needed: the build uses the C# compiler included in Windows.

### Files you need from Tech Tool

| File | Used for |
|---|---|
| `SharedDlls\VolvoIt.Baf.Utility.dll` | Building. It defines the interface of the login window |

It is part of every Tech Tool installation and it is only read during the build. It is not included here because it belongs to Volvo: **please do not add it to this repository, to a fork or to a release.**

### Steps

1. Install Tech Tool on the computer.
2. Download or clone this repository.
3. Open a command prompt in the folder of the repository and run:

   ```bat
   cd RememberLogin
   build.cmd
   ```

   If Tech Tool is not in `C:\Program Files (x86)\Tech Tool\Tech Tool`, give its folder:

   ```bat
   build.cmd "D:\Path\To\Tech Tool"
   ```

4. When it says `Build succeeded.`, `Remember Login.exe` and `TechToolUser.Login.dll` are in the `RememberLogin` folder.

### Problems

- **`File not found: ...VolvoIt.Baf.Utility.dll`**: Tech Tool is not in that folder. Give the folder that contains `VolvoIt.Baf.Core.Ui.exe`.
- **Access denied when writing the files**: close `Remember Login.exe` and build again.
- **The antivirus blocks the program**: it is not digitally signed, so some antivirus programs may report it. Review the source code, build it yourself and decide whether to trust it.

## How it works

Tech Tool reads from its configuration file which class shows the login window. This program sets it to `TechToolUser.RememberedLoginWindow`, a small class that opens the original window and fills in its fields.

| Folder | Contents |
|---|---|
| `RememberLogin/src/App` | `Remember Login.exe`: windows, settings, installation and restoration |
| `RememberLogin/src/App/Languages` | Texts, one file for each language |
| `RememberLogin/src/LoginDll` | `TechToolUser.Login.dll`: fills in the login window |
| `RememberLogin/src/Shared` | Saved preferences and version, used by both |

Command line: `"Remember Login.exe" /restore` restores the original login. `/silent` shows no windows, `/folder <path>` sets the Tech Tool folder and `/language <code>` the language.

## License

[MIT](LICENSE). It covers only the files of this repository, not Tech Tool.

The name in the header is drawn with the [Google Sans](https://github.com/googlefonts/googlesans) font (SIL Open Font License 1.1).
