# ⌨️ Typing Tutor – WPF MVVM Typing Speed Test

A **dark-mode typing speed test application** built using **WPF (C#) and MVVM architecture**, designed to practice typing, track speed (WPM), accuracy, and provide a real typing-app experience with a **custom blinking cursor**.

This project was built **step by step for learning WPF + MVVM through hands-on implementation**.

---

## ✨ Features

- 🎯 Random paragraph generation (from predefined paragraphs)
- ⏱ Timer starts on first keystroke
- ⚡ Live WPM (Words Per Minute) calculation
- 🎯 Accuracy calculation
- 🎨 Character-by-character coloring  
  - Grey → not typed  
  - White → correct  
  - Red → incorrect
- ❌ Cursor does not move forward on wrong keystroke
- 🖱 Custom blinking cursor (`|`)
  - Moves only on correct input
  - Clearly shows blank spaces
  - No layout shifting
- 🌙 Dark mode UI
- 🔄 Restart / Load new paragraph button  
  - Resets time, WPM, accuracy  
  - Loads a new random paragraph
- 🧠 Pure MVVM logic  
  - No business logic in XAML  
  - Minimal, UI-only code-behind

---

## 🧱 Architecture

The project follows **MVVM (Model–View–ViewModel)** strictly.

