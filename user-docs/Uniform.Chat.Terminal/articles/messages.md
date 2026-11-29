---
title: Messages
uid: Uniform.Chat.Terminal.Messages.Article
---
# Messages

## Formatting

**Markdown** you type is sent formatted, so clients such as Element show bold, links and code:

| You type | Others see |
|---|---|
| `**bold**`, `_italic_`, `~~strike~~` | **bold**, _italic_, ~~strike~~ |
| `` `code` `` | `code` |
| `[the spec](https://spec.matrix.org)` | a link named "the spec" |
| `https://example.org` | a clickable link |

Names completed with Tab become mentions, which notify that person. HTML you type is shown as text, not run as markup. `/plain` at the start of a line sends it exactly as typed.

Others' formatting shows as text: `*bold*`, `_italic_`, `~strike~`, `` `code` ``, `• list items`, `> quotes`, code blocks as they are, links as `name (address)`, mentions by display name, and spoilers as `[spoiler]`.

## Acting on messages

**Ctrl+Up** selects the newest message, the arrow keys move, and **Enter** shows its actions. Esc returns to the input line.

| Action | Key | What it does |
|---|---|---|
| Reply | R | The input line shows `[re nick]`, and your next message replies. Esc cancels. |
| React | A | Pick a common emoji, or type your own. |
| Edit | E | Your own messages. The text moves to the input line, marked `[edit]`; Enter saves, Esc cancels. |
| View image | V | Images. Opens the full image in a viewer. |
| Save file | S | Attachments. Saves the file; see [Files and images](xref:Uniform.Chat.Terminal.Files.Article). |
| Play | Y | Audio. Plays it; while it plays, the action is Stop (T). |
| Open link | L | Room and user links, such as `https://matrix.to/#/#room:server`: opens a room you are in or your direct chat, or offers to join the room or start a chat. With several links, pick one. |
| Delete | D | Your own messages, after you confirm. Deletes it for everyone. |
| Report | P | Others' messages. Reports it, with the reason you pick. |
| Block sender | B | Others' messages. Blocks the sender, as `/ignore` does. |

Replies show what they answer, like `<bob> [re alice: lunch at noon?] sure`.

## Reporting and blocking

**Reports** of spam, harassment, sexual or violent content, or anything illegal go to the admins of your server; the reported person is not told. A message is reported from its actions, a person with `/report @user:server`, and the open room with `/report`.

**`/ignore @user:server`** blocks someone: their messages and invites no longer show on any of your devices, and they are not told. `/ignore` alone lists whom you block, and `/unignore @user:server` shows their new messages again.
