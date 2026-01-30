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


---

# Smart Factory

A **smart factory** is essentially a highly digitized and connected production facility that uses advanced technologies to improve efficiency, flexibility, and quality in manufacturing. Think of it as a traditional factory “leveled up” with intelligence.

Here’s a detailed breakdown:

## A. **Core Concept**

A smart factory integrates **cyber-physical systems** (CPS), which means machines, sensors, and computers are connected to the internet and can communicate, make decisions, and optimize processes automatically.

## B. **Key Features**

* **Automation & Robotics:** Machines can perform tasks with minimal human intervention.
* **IoT (Internet of Things):** Sensors on equipment collect real-time data on performance, temperature, production speed, etc.
* **AI & Data Analytics:** Uses data to predict failures, optimize production schedules, and improve quality.
* **Digital Twin:** Virtual replicas of the factory that allow testing of changes without affecting real production.
* **Flexible Manufacturing:** Can quickly adapt to new products or changes in demand.
* **Self-optimization:** Systems detect inefficiencies and automatically adjust parameters.

## C. **Benefits**

* Higher efficiency and productivity.
* Reduced downtime through predictive maintenance.
* Improved product quality.
* Lower operational costs over time.
* Better decision-making through real-time data insights.

## C. **Technologies Involved**

* Industrial IoT (IIoT)
* Artificial Intelligence and Machine Learning
* Cloud computing
* Augmented Reality (AR) for maintenance and training
* Big data analytics
* Advanced robotics


### **1. IoT as the data foundation**

* **Role:** IoT devices and sensors on the production line collect real-time data (temperature, vibration, production counts, energy usage, etc.).
* **Storage:** Data is sent to a **central database** (SQL, NoSQL, or time-series databases like InfluxDB) for historical tracking and analysis.
* **Notes:** Make sure your IoT devices can either push data continuously or stream it efficiently to your storage system.

---

### **2. Python apps / AI layer**

* **Purpose:** Your Python application reads data from the database and processes it.
* **How AI fits in:**

  * Use **LLMs (like GPT or specialized models like OLAMA)** to summarize, analyze, or interpret production data.
  * Example: “Which machine is most likely to fail in the next 48 hours?” or “Summarize production efficiency today compared to last week.”
  * You can also use traditional **machine learning** (scikit-learn, PyTorch, TensorFlow) for predictive maintenance, anomaly detection, or optimization.

---

### **3. Feedback / visualization**

* **Output to a big screen** for operators or management.
* Options:

  * **Web dashboard:** HTML/CSS/JavaScript with frameworks like React or Flask front-end.
  * **Desktop app:** WPF (C#) or PyQt for Windows apps.
* **Dynamic data:** Your Python app can update the front-end in real-time (WebSockets, REST API, or SignalR for WPF).

---

### **4. Optional: Automated actions**

* If you want to go further, your Python app could **send commands back to machines** (via PLCs or IoT controllers) based on AI insights:

  * Adjust machine speed
  * Trigger maintenance alerts
  * Optimize production schedules

---

✅ **Summary Flow:**

**IoT Sensors → Database → Python App → AI/LLM/Analytics → Feedback → Big Screen / Operator**

---

```
   [IoT Sensors]
        |
        v
   [ Database ]
        |
        v
 [Python / AI App]
  (LLM, ML, OLAMA)
        |
   +----+----+
   |         |
   v         v
[Big Screen]  [Feedback / Actions]
(Dashboard)   (Optional PLC Control)
```

This shows your full pipeline: **IoT → Database → AI → Dashboard / Feedback** in a simple 2D layout that can be easily converted into a real diagram later.







