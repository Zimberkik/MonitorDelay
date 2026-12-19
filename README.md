# MonitorDelay

> Крошечная Windows-утилита: запустил — через 3 секунды мониторы гаснут, программа выходит.

Включить обратно — любое движение мыши или нажатие клавиши. Один exe на 4 КБ, без консольного окна и без зависимостей.

## Что делает

- Ждёт 3 секунды (чтобы успеть убрать руки).
- Отправляет системе `WM_SYSCOMMAND` / `SC_MONITORPOWER` с параметром «выключить».
- Завершается — в памяти ничего не висит.

## Скачать

**[MonitorDelay 1.0 →](https://github.com/Zimberkik/MonitorDelay/releases/latest)**

Файл: `MonitorDelay-1.0.exe`. Просто запустить, права администратора не нужны.

## Как работает

```csharp
Thread.Sleep(3000);                                   // задержка 3 сек
SendMessage(new IntPtr(0xffff), 0x0112, (IntPtr)0xF170, (IntPtr)2);  // WM_SYSCOMMAND / SC_MONITORPOWER
```

`0xF170` — команда «питание монитора», `2` — выключить.

## Сборка

```powershell
C:\Windows\Microsoft.NET\Framework64\v4.0.30319\csc.exe /nologo /target:winexe /optimize+ /out:bin\MonitorDelay.exe src\MonitorDelay.cs
```

Компилятор уже есть в Windows — ничего ставить не надо.

## Настройка

Поменять задержку — правь `Thread.Sleep(3000)` (миллисекунды) и пересобирай.

## Структура

| Путь | Что это |
|---|---|
| `src\MonitorDelay.cs` | исходник (весь код — 20 строк) |
| `bin\MonitorDelay.exe` | готовая программа |
| `README-оригинал.txt` | старый текстовый readme |

## Лицензия

MIT — делай что хочешь, только сохрани копирайт. См. [LICENSE](LICENSE).

---

Часть коллекции **ZimSoft** → [все проекты](https://github.com/Zimberkik)
