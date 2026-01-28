# 🤖🌱 Multi-Agent Ecosystem Simulation (AI Project)

This is a **personal AI project** focused on simulating a clean and sustainable virtual environment using **multiple autonomous agents**.

The simulation takes place on a **dirty terrain** where three AI-driven agents collaborate to maintain environmental stability. Each agent uses a **different decision-making architecture**, allowing me to explore and compare multiple AI paradigms within the same system.

---

## 🧠 AI Agents & Behaviors

### 🔹 Agent 1 – Finite State Machine (FSM)
This agent uses classic FSM logic with condition-driven state transitions:

- Randomly explores the terrain  
- Collects garbage upon collision  
- Disposes of garbage when inventory reaches a threshold (2 items)  

This agent demonstrates practical FSM usage in a dynamic environment.

---

### 🔹 Agent 2 – Utility-Based AI
This agent makes decisions using a **utility function** based on environmental data and manually weighted priorities.

Possible actions include:
- Watering trees  
- Planting new trees  
- Collecting garbage  

The agent continuously evaluates the environment and selects the **most beneficial action** in real time.

---

### 🔹 Agent 3 – Behavior Tree (BT)
This agent uses a **hierarchical behavior tree** to manage decision-making:

- Waters trees when detected  
- Heals cactus when encountered  
- Otherwise wanders until a relevant target is found  

This setup highlights how behavior trees provide **clean, scalable, and readable AI logic**.

---

## 🌍 Project Goal

The goal of this project is to explore:
- AI navigation and movement  
- Decision-making systems  
- Cooperation between autonomous agents  

By combining **FSM, Utility-Based AI, and Behavior Trees** in one ecosystem, the project shows how different AI architectures can **coexist and complement each other**.

---

## 🚧 Project Status

This project was built independently as a hands-on experiment to deepen my understanding of **game AI, autonomous agents, and environmental simulations**. Further improvements may include optimization, new agent roles, and expanded environmental interactions.
