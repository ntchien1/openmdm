# OpenMDM - Transparent Mobile Device Management & Attendance System

[![License](https://shields.io)](https://opensource.org)
[![Platform](https://shields.io)]()

OpenMDM is a fully open-source, high-performance Mobile Device Management (MDM) and real-time attendance enforcement system. This project is built specifically to address the balance between corporate data security and employee privacy transparency.

By open-sourcing 100% of our code, we eliminate the "black box" nature of traditional MDM software. Every user, developer, and organization can audit exactly how data is processed, ensuring no hidden tracking or privacy violations.

---

## 🔒 The Transparency & Privacy Manifesto

Traditional MDM solutions often raise concerns about corporate surveillance. OpenMDM is architected on the principle of **Informed Consent and Technical Separation**:

1. **No Low-Level Hardware Lock (For BYOD):** Instead of permanently disabling hardware via intrusive device admin privileges on personal devices, this system uses an **Application Overlay UI (Virtual Lock)**.
2. **Context-Aware Enforcement:** The camera screen blurring/overlay is strictly active **ONLY** when the system detects an active `IN` work-shift status. 
3. **No Private Data Harvesting:** The source code contains zero modules for reading personal SMS, photos, call logs, or personal messaging apps (Zalo, Messenger, WhatsApp, etc.). 
4. **Local Audit Trail:** Employees can view the local activity logs directly inside the mobile app to verify every command sent by the server.

---

## 🛡️ Data Sovereignty & Zero Third-Party Leakage

With OpenMDM, your data belongs exclusively to you. Because the entire ecosystem is open-source and deployable On-Premises:
* **No Third-Party Servers:** Attendance logs, device statuses, and WebSocket sessions are processed entirely within your local MariaDB and Redis infrastructure.
* **Compile from Source:** Organizations can audit, modify, and compile their own APK and Backend binaries, ensuring 100% supply chain security with zero risk of hidden backdoors.

---

## 🏗️ Architecture Overview

The system consists of three main decoupled components designed for high-throughput and low-latency (<10ms response time):

*   **Backend API (.NET Core):** Handles attendance logs from hardware machines, manages states, and dispatches real-time commands via SignalR WebSockets.
*   **Cache & Routing Layer (Redis/Valkey):** Manages real-time active user states (`IN`/`OUT`) and active WebSocket connection mappings with an automated self-cleaning zombie connection mechanism.
*   **Relational Storage (MariaDB):** Stores immutable raw attendance logs for accounting and a high-speed replica key-value table (`UserStatus`) for resilient failover.
*   **Mobile Agent (Java Android):** Runs a persistent Foreground Service that listens to server commands and manages the secure UI Overlay to shade the camera during working hours.

---

## 📜 License & Intellectual Property

This project is licensed under the **Apache License 2.0**. 

### What You CAN Do:
*   **Commercial Use:** You can commercialize this software, bake it into your proprietary products, or sell it as a service (SaaS) to other businesses.
*   **Modification:** You can modify, extend, or rewrite any part of the codebase to suit your home, organizational, or corporate needs.
*   **Distribution:** You are allowed to distribute the original or modified source code.

### What You MUST Do:
*   **Attribution:** You must include a copy of the original copyright notice and the Apache 2.0 License in all copies or substantial portions of the software.
*   **State Changes:** If you modify any existing files, you must add a prominent notice stating that you changed the files.

### Warranty Disclaimer:
*   The software is provided **"AS IS"**, without warranty of any kind. The authors or copyright holders shall not be liable for any claim, damages, or other liability arising from the use of this software.

---

## 🚀 Getting Started

*(Instructions on how to clone, configure `appsettings.json`, setup Redis, and build the Android APK go here)*

## 🤝 Contributing

We welcome security audits, bug reports, and feature pull requests. Let's build a safer, more transparent workplace together.
