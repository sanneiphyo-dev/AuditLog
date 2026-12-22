# AuditLog

**Audit Log** ဆိုတာ system ထဲမှာ **ဘယ်သူက၊ ဘယ်အချိန်၊ ဘာလုပ်ခဲ့လဲ၊ ဘာပြောင်းသွားလဲ (Before → After)** ဆိုတာကို မှတ်တမ်းတင်ထားတဲ့ log ဖြစ်ပါတယ်။

## DB Log vs Text Log

| အမျိုးအစား | ဘယ်လိုသိမ်းလဲ | အားသာချက် | အသုံးများတဲ့နေရာ |
| --- | --- | --- | --- |
| **DB Log** | Database table ထဲ row အနေနဲ့ သိမ်း | ရှာရလွယ်၊ filter/report ထုတ်လွယ်၊ structured ဖြစ် | Audit Log (ငွေလွှဲ၊ limit ပြောင်း၊ user ပြင်) |
| **Text Log** | `.txt` / `.log` file ထဲ စာသားအနေနဲ့ သိမ်း | သိမ်းရမြန်၊ database မလို၊ setup လွယ် | Debug / Error / System trace log |

> **ရိုးရိုးရှင်းရှင်း မှတ်ရန်** — "ဘာ Error တက်လဲ" ကြည့်ချင်ရင် **Text Log** သုံးပါ။ "ဘယ်သူ ဘာလုပ်သွားလဲ" ပြန်စစ်ချင်ရင် **DB Log (Audit Log)** သုံးပါ။ (ဒီ sample မှာတော့ စမ်းရလွယ်အောင် database အစား memory ထဲမှာပဲ သိမ်းပြထားပါတယ်။)

## MediatR အလုပ်လုပ်ပုံ

```mermaid
flowchart LR
    A[BL_TransferService] -->|mediator.Publish| B[MediatR]
    B -->|Notify| C[BL_TransferAuditEventHandler]
    C -->|SaveAuditLog| D[DA_AuditLogRepository]
```

1. `AddMediatR(...)` — Project ထဲက `INotificationHandler<T>` တွေကို အလိုအလျောက် register လုပ်တယ်။
2. `INotification` — ပို့မယ့် **Event** (`TransferAuditEvent`)။
3. `mediator.Publish(...)` — `BL_TransferService` က event ပို့လိုက်ရုံပဲ၊ handler ကို တိုက်ရိုက် မသိပါဘူး။
4. `INotificationHandler<TransferAuditEvent>` — MediatR က `Handle(...)` ကို အလိုအလျောက် ခေါ်ပြီး `SaveAuditLog(...)` နဲ့ သိမ်းပေးတယ်။

## Folder Structure

```text
AuditLog/
├── Program.cs
├── Features/
│   ├── BL_TransferService.cs
│   ├── BL_TransferAuditEventHandler.cs
│   └── DA_AuditLogRepository.cs
└── Models/
    ├── AuditLogRecord.cs
    └── TransferAuditEvent.cs
```

## Run

```bash
dotnet run
```
