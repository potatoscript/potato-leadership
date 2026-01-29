# Leadership System

## Overview
Internal CAD system for 2D/3D modeling and structural components.

## Tech Stack
- Language: C# / C++ (as applicable)
- UI: WPF
- DB: SQLite
- CI: GitHub Actions

## Rules
- No work without a GitHub Issue
- No direct push to main
- All architectural decisions documented

## Documentation Policy
- GitHub `/docs` is the single source of truth.
- Google Drive documents are explanatory only.

---


# 🧭 What a Development Leader Actually Does (Daily Reality)

A leader **does NOT code all day**.
A leader **protects the system, the team, and the delivery**.

Think in **3 responsibilities**:

1️⃣ Protect the architecture
2️⃣ Unblock people
3️⃣ Keep delivery predictable

---

# 🕘 Leader Daily Routine (Realistic Day)

## 09:00 – 09:20 → Situation Awareness

**What you check first (always):**

* 🔍 GitHub Issues (new, blocked, unclear)
* 🔍 PRs waiting for review
* 🔍 CI failures (GitHub Actions)

**What you do:**

* Re-label issues
* Assign owners
* Mark blockers

**Rule:**

> If you don’t know the current state, you’re not leading.

---

## 09:20 – 09:35 → Daily Standup (15 min max)

You **run** the meeting.

### Format (strict):

Each person answers:

1. What did you finish?
2. What are you blocked on?
3. Do you need a decision?

### Your job:

* Stop rambling
* Identify blockers
* Decide immediately if possible

🚫 No design discussions here.

---

## 09:35 – 11:00 → Architecture & Code Control

This is your **highest-value time**.

### What you do:

* Review PRs
* Enforce ADRs
* Check boundaries

### What you look for:

* Layer violations
* Geometry in UI
* DB access in ViewModel
* Missing tests

### What you say:

> This violates ADR-002. Please refactor.

No emotion. Just rules.

---

## 11:00 – 12:00 → Deep Work (Selective Coding)

You **do not code everything**.

You code:

* Hard parts
* Risky parts
* Core abstractions

Examples:

* GeometryEngine core
* Repository base class
* Migration logic

🚫 Don’t steal easy tasks from juniors.

---

## 12:00 – 13:00 → Lunch (Yes, seriously)

A tired leader makes bad decisions.

---

## 13:00 – 14:00 → Communication & Documentation

### What you update:

* ADRs (if needed)
* Architecture docs
* Decision notes

### What you post in Teams:

> Decision recorded in ADR-004. Please follow this going forward.

This prevents future arguments.

---

## 14:00 – 15:30 → Blocker Removal

This is **pure leadership**.

Examples:

* Clarify unclear requirements
* Decide between two technical approaches
* Talk to product/management
* Shield team from scope creep

If someone is blocked → **you fix it**.

---

## 15:30 – 16:30 → Risk & Quality Check

You ask:

* Are we accumulating tech debt?
* Any geometry bugs?
* Any DB risks?
* CI unstable?

You may create:

* Tech-debt issues
* Refactor tickets
* Risk notes

---

## 16:30 – 17:30 → Planning & Mentoring

### Planning:

* Break future work into issues
* Ensure tickets are small and clear

### Mentoring:

* Review a junior’s PR carefully
* Explain *why*, not just *what*

Japanese teams value this highly.

---

# 🧠 What a Leader Thinks About (All Day)

Not:

> “How do I implement this?”

But:

* “Where does this belong?”
* “Will this scale?”
* “Can someone else maintain this?”
* “What breaks in 6 months?”

---

# ❌ What Leaders Do NOT Do

🚫 Micromanage
🚫 Rewrite code silently
🚫 Argue emotionally
🚫 Skip documentation
🚫 Accept “temporary hacks” without tickets

---

# 🧱 Leader vs Senior Developer (Clear Difference)

| Senior Dev       | Leader                          |
| ---------------- | ------------------------------- |
| Writes good code | Protects system                 |
| Solves tasks     | Solves people & system problems |
| Thinks locally   | Thinks globally                 |
| Optimizes code   | Optimizes flow                  |

---

# 🇯🇵 Leader Behavior in Japanese Teams

Very important.

### What works:

* Calm tone
* Written decisions
* Consistency
* Predictability

### What fails:

* Loud opinions
* Sudden changes
* Unwritten rules

### Phrase you should use often:

> 設計としては、この方針でいきます。

That signals leadership without conflict.

---

# 🏁 The One-Line Definition

> **A development leader creates clarity, removes friction, and protects the future of the system.**


