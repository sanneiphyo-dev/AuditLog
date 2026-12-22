# AuditLog

**Audit Log** ဆိုတာ system ထဲမှာ **ဘယ်သူက၊ ဘယ်အချိန်၊ ဘာလုပ်ခဲ့လဲ၊ ဘာပြောင်းသွားလဲ (Before → After)** ဆိုတာကို မှတ်တမ်းတင်ထားတဲ့ log ဖြစ်ပါတယ်။

## Mediator Pattern
Mediator Pattern ဆိုတာ Object တွေ တစ်ခုနဲ့တစ်ခု တိုက်ရိုက် မဆက်သွယ်ဘဲ အလယ်က ကြားခံ (Mediator) တစ်ခုကနေတစ်ဆင့်သာ ဆက်သွယ်စေတဲ့ Design Pattern တစ်ခု ဖြစ်ပါတယ်။

## DB Log vs Text Log

| အမျိုးအစား | ဘယ်လိုသိမ်းလဲ | အားသာချက် | အသုံးများတဲ့နေရာ |
| --- | --- | --- | --- |
| **DB Log** | Database table ထဲ row အနေနဲ့ သိမ်း | ရှာရလွယ်၊ filter/report ထုတ်လွယ်၊ structured ဖြစ် | Audit Log (ငွေလွှဲ၊ limit ပြောင်း၊ user ပြင်) |
| **Text Log** | `.txt` / `.log` file ထဲ စာသားအနေနဲ့ သိမ်း | သိမ်းရမြန်၊ database မလို၊ setup လွယ် | Debug / Error / System trace log |

> **ရိုးရိုးရှင်းရှင်း မှတ်ရန်** — "ဘာ Error တက်လဲ" ကြည့်ချင်ရင် **Text Log** သုံးပါ။ "ဘယ်သူ ဘာလုပ်သွားလဲ" ပြန်စစ်ချင်ရင် **DB Log (Audit Log)** သုံးပါ။ (ဒီ sample မှာတော့ စမ်းရလွယ်အောင် database အစား memory ထဲမှာပဲ သိမ်းပြထားပါတယ်။)

## အလုပ်လုပ်ပုံ (Flow)

```mermaid
flowchart LR
    A[Program.cs] --> B[BL_TransferService]
    B -->|Publish Event| C[MediatR]
    C -->|Notify| D[BL_AuditLogEventHandler]
    D -->|SaveAuditLog| E[DA_AuditLogRepository]
```

1. `BL_TransferService` က `TransferMoneyAsync` လုပ်ပြီး event publish လုပ်တယ်။
2. `MediatR` က သက်ဆိုင်ရာ Handler (`BL_AuditLogEventHandler.cs`) ကို ခေါ်ပေးတယ်။
3. Handler က `AuditLogRecord` ကို `SaveAuditLog(...)` နဲ့ `DA_AuditLogRepository` ထဲ သိမ်းတယ်။
4. `Program.cs` က `GetAllAuditLogs()` နဲ့ log အားလုံးကို ထုတ်ပြတယ်။

## Folder Structure

```text
AuditLog/
├── Program.cs
├── Features/
│   ├── AuditLog/
│   │   ├── BL_AuditLogEventHandler.cs   (Handle audit events)
│   │   └── DA_AuditLogRepository.cs     (SaveAuditLog & GetAllAuditLogs)
│   └── Transfer/
│       └── BL_TransferService.cs        (TransferMoneyAsync)
└── Models/
    └── AuditLog/
        ├── AuditLogRecord.cs            (Audit log data model)
        └── AuditLogEvents.cs            (TransferAuditEvent)
```

## Run

```bash
dotnet run
```
