# SimpleSnakeGame
Snake game
# 🐍 Simple Snake Game

[![C#](https://img.shields.io/badge/C%23-239120?style=for-the-badge&logo=c-sharp&logoColor=white)](https://learn.microsoft.com/ru-ru/dotnet/csharp/)
[![.NET](https://img.shields.io/badge/.NET-5C2D91?style=for-the-badge&logo=.net&logoColor=white)](https://dotnet.microsoft.com/)
[![Windows Forms](https://img.shields.io/badge/Windows_Forms-0078D6?style=for-the-badge&logo=windows&logoColor=white)](https://learn.microsoft.com/ru-ru/dotnet/desktop/winforms/)

## 📋 Описание

**Simple Snake Game** — классическая игра "Змейка", реализованная на C# с использованием Windows Forms. 

Особенность проекта в том, что весь интерфейс создаётся программно в коде, без использования визуального дизайнера (WinForms Designer). Это позволяет лучше понимать, как работает событийная модель и управление элементами управления в рантайме.

## 🎮 Игровой процесс

- Управление змейкой с помощью стрелок на клавиатуре (↑ ↓ ← →).
- Цель — съесть красную "еду" и увеличить длину змейки.
- Игра заканчивается при столкновении со стеной или собственным хвостом.
- Счёт увеличивается с каждой съеденной едой.

## 🛠️ Технологический стек

- **Язык:** C#
- **Платформа:** .NET (укажи версию, например, .NET 6 или .NET Framework 4.8)
- **UI-фреймворк:** Windows Forms
- **Графика:** GDI+ (рисование через `Paint`-событие)
- **Управление:** Клавиатурные события `KeyDown`/`KeyUp`
- **Игровой цикл:** Таймер (`System.Windows.Forms.Timer`)

## 🚀 Запуск

### Требования
- Windows 7/10/11
- [.NET SDK / Runtime](https://dotnet.microsoft.com/download) (соответствующая версия)

### Инструкция
1. Склонируй репозиторий:
```bash
git clone https://github.com/[твой-логин]/[название-репозитория].git