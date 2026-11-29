---
title: Outbox
uid: Uniform.Matrix.Client.Outbox.Article
---
# Outbox

**Messages** are written to the `Outbox` table first, then sent in order. Each message gets its transaction ID when queued and keeps it across retries and restarts, so the server never stores a resent message twice. A transient failure (network, 5xx, rate limit) keeps the message and pauses the queue to keep order; a permanent rejection (e.g. not in the room) marks it Failed and moves on. If the app crashes after the server accepted a message but before it was marked Sent, its echo in sync carries the transaction ID and confirms it.

**[`EnqueueFileAsync`](xref:Uniform.Matrix.Client.Services.OutboxSender.EnqueueFileAsync*)** copies a file into the account's `outbox` folder, so it can be queued without a network. The sender uploads it, encrypted where the room is, records the content that refers to the upload, deletes the copy, and then sends the message.

**[`CancelAsync`](xref:Uniform.Matrix.Client.Services.OutboxSender.CancelAsync*)** and [`EditAsync`](xref:Uniform.Matrix.Client.Services.OutboxSender.EditAsync*) change a message only while it is unsent. They wait for a send under way, and the sender reads each message again just before sending it, so a cancelled message is never sent and an edited one goes as edited.
