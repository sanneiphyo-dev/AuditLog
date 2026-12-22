# AuditLog

**Audit Log** ဆိုတာ system ထဲမှာ **ဘယ်သူက၊ ဘယ်အချိန်၊ ဘာလုပ်ခဲ့လဲ၊ ဘာပြောင်းသွားလဲ (Before → After)** ဆိုတာကို မှတ်တမ်းတင်ထားတဲ့ log ဖြစ်ပါတယ်။

## DB Log vs Text Log

| အမျိုးအစား | ဘယ်လိုသိမ်းလဲ | အားသာချက် | အသုံးများတဲ့နေရာ |
| --- | --- | --- | --- |
| **DB Log** | Database table ထဲ row အနေနဲ့ သိမ်း | ရှာရလွယ်၊ filter/report ထုတ်လွယ်၊ structured ဖြစ် | Audit Log (ငွေလွှဲ၊ limit ပြောင်း၊ user ပြင်) |
| **Text Log** | `.txt` / `.log` file ထဲ စာသားအနေနဲ့ သိမ်း | သိမ်းရမြန်၊ database မလို၊ setup လွယ် | Debug / Error / System trace log |

> **ရိုးရိုးရှင်းရှင်း မှတ်ရန်** — "ဘာ Error တက်လဲ" ကြည့်ချင်ရင် **Text Log** သုံးပါ။ "ဘယ်သူ ဘာလုပ်သွားလဲ" ပြန်စစ်ချင်ရင် **DB Log (Audit Log)** သုံးပါ။ (ဒီ sample မှာတော့ စမ်းရလွယ်အောင် database အစား memory ထဲမှာပဲ သိမ်းပြထားပါတယ်။)

## အလုပ်လုပ်ပုံ (Flow)

```mermaid
flowchart LR
    A[Program.cs] --> B[BL_Transfer]
    B -->|Publish Event| C[MediatR]
    C -->|Notify| D[BL_AuditLog Handler]
    D -->|Save| E[DA_AuditLog]
```

1. `BL_Transfer` က action လုပ်ပြီး event publish လုပ်တယ်။
2. `MediatR` က သက်ဆိုင်ရာ Handler (`BL_AuditLog.cs`) ကို ခေါ်ပေးတယ်။
3. Handler က `AuditRecord` ကို `DA_AuditLog` ထဲ သိမ်းတယ်။
4. `Program.cs` က သိမ်းထားတဲ့ log တွေကို ထုတ်ပြတယ်။

## Folder Structure

```text
AuditLog/
├── Program.cs
├── Features/
│   ├── AuditLog/
│   │   ├── BL_AuditLog.cs     (MediatR Handlers)
│   │   └── DA_AuditLog.cs     (Save & GetAll)
│   └── Transfer/
│       └── BL_Transfer.cs     (Business Logic + Event Publish)
└── Models/
    └── AuditLog/
        ├── AuditRecord.cs     (Audit Log Model)
        └── AuditEvents.cs     (TransferEvent, LimitEvent)
```

## Run

```bash
dotnet run
```
