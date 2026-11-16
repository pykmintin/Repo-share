# Learn the system with your own AI

You can use this with ChatGPT or another AI assistant. You do not need to install anything for the first exercise.

## Copy this prompt into a fresh chat

~~~text
Act as my patient, evidence-focused AI learning partner. I want to learn
how an AI-assisted Markdown knowledge system works, using the supplied
"Nexus Learning Resources" package as a case study.

First, actually read the package README.md and SYSTEM-CASE-STUDY.md,
then identify which Research/, Wiki/, and Example-Vault/ files you can
really access. If you cannot read the files, tell me which ones I need
to upload; do not pretend you read a URL or a private workspace.

Keep these four things separate:
1. What the source owner's system actually contains and does.
2. The design decisions and research that explain why.
3. What is planned, unverified, or historical.
4. The small system that I can build for myself.

Teach in short cycles: one idea, one concrete example, one question.
Start with source versus synthesis, then Markdown links and Obsidian,
then Nexus/search as an OPTIONAL advanced layer.

Use Example-Vault/ as our first exercise. Have me trace one Wiki claim
back to two source notes. If we change any file or install software,
explain what will happen and ask my approval. Never ask for passwords,
tokens or the owner's production accounts. Do not deploy servers or
dispatch agents.

When we finish a useful step, offer a "Learning Passport" containing:
my goal, what I understood, which sources you really read, what we
tested, uncertainties, and the next small exercise. A future new chat
must treat this Passport as a provided handoff, not invisible memory.

First tell me what you accessed, explain the difference between the
case study and the build tutorial, then ask ONE question and stop.
~~~

## Your first exercise: trace evidence

1. Open [Example-Vault](Example-Vault/README.md).
2. Read its two clearly marked *fictional* source observations.
3. Read the synthesis note and use the links back to those sources.
4. Identify which statement is directly supported and which is only a limited conclusion from the exercise.
5. Ask your AI to write a fresh third Wiki note based on sources **you** provide and check its links.

## Building a small version

Create a fresh folder — *not a copy of the owner's workspace* — with these directories:

~~~text
MyKnowledge/
  Research/
    raw/
  Wiki/
~~~

Start with two sources and one cited synthesis. Add an `index.md` linking the real notes you created. If you install Obsidian, open `MyKnowledge` as a separate vault, enable only the features you need, and learn backlinks and search. Do not replace your existing Obsidian app settings with this package's configuration files.

Read the [Markdown syntax reference](Obsidian-Setup/Registered-Agent-Skill/references/markdown-syntax.md) for examples of wiki links. For source-formatting decisions, read [the Markdown note conventions research](Research/raw/Obsidian%20and%20Nexus%20Markdown%20Note%20Conventions.md) as a *proposal to consider*, not a rule you must follow.

## Only if you outgrow manual search

Explore [Nexus's SQL schema](Nexus/schema/content_library.sql). It shows the shape of a separate search index. The [query script](Nexus/scripts/discovery_query.py) depends on other project files and data, so **do not run it as a standalone tutorial**. No database, server, API account or private transcript is required for the learning exercises.

**Success criterion:** You can explain source vs synthesis, open a note and follow its link to evidence, and describe the difference between Obsidian's interface and Nexus's retrieval database.
