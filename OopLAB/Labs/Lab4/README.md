# Лабораторная работа 4: Инкапсуляция

## Вариант 2

### Общее описание
Лабораторная работа посвящена изучению принципов инкапсуляции, абстрактных классов и интерфейсов в контексте медицинской информационной системы.

---

## Задание 2.4.1: Абстрактные классы

### Описание
Создание иерархии медицинских сущностей с использованием абстрактных классов, защищённых полей и методов, виртуальных методов и паттерна Template Method.

### Компоненты

#### MedicalEntity (абстрактный базовый класс)
- **Защищённые поля:**
  - `_id: string` - уникальный идентификатор
  - `_lastModified: DateTime` - дата последнего изменения

- **Абстрактные методы:**
  - `Validate(): bool` - валидация сущности
  - `Save(): bool` - сохранение сущности
  - `GenerateId(): string` - защищённый метод генерации ID

- **Абстрактное свойство:**
  - `EntityType: string` - тип сущности (только геттер)

- **Виртуальные методы:**
  - `GetMetadata(): Dictionary<string, string>` - получение метаданных

- **Невиртуальный метод (Template Method):**
  - `SaveEntity(): bool` - строго определённый порядок: Validate() → Save()

#### ClinicalDocument (абстрактный класс, наследует MedicalEntity)
- **Защищённые поля:**
  - `_status: string` - статус документа
  - `_signatures: List<string>` - список подписей

- **Абстрактные методы:**
  - `Sign(string doctorId): bool` - подписание документа
  - `GetSignatures(): List<string>` - получение подписей
  - `CalculateValidity(): DateTime` - расчёт сроков действия

- **Виртуальный метод:**
  - `Archive(): void` - архивирование документа

#### Конкретные классы:

1. **MedicalCertificate** (наследует ClinicalDocument)
   - Поля: certificateType, issuingDoctorId, validUntil
   - Статический счётчик для генерации ID (MC-XXXX)
   - Реализованы все абстрактные методы

2. **DischargeReport** (наследует ClinicalDocument)
   - Поля: patientId, admissionDate, dischargeDate, dischargeSummary
   - Статический счётчик для генерации ID (DR-XXXX)
   - Переопределение Archive() с доп. функциональностью

3. **SurgicalReport** (наследует ClinicalDocument)
   - Поля: surgeryType, surgeonId, assistants (List<string>), durationMinutes, complications
   - Статический счётчик для генерации ID (SR-XXXX)
   - Проверка подписей (первая - от хирурга)

4. **LabReport** (наследует ClinicalDocument)
   - Поля: testResults (Dictionary<string, string>), labTechnicianId, reviewingDoctorId
   - Статический счётчик для генерации ID (LR-XXXX)
   - Двухуровневая подпись (техник → врач)

### Демонстрация (Demo_2_4_1)
- Создание и работа с различными типами документов
- Вызов виртуальных методов через базовый класс
- Демонстрация Template Method pattern
- Получение метаданных

---

## Задание 2.4.2: Интерфейсы

### Описание
Создание системы интерфейсов для описания различных возможностей медицинских сущностей и их множественная реализация в различных классах.

### Интерфейсы

#### Базовые интерфейсы

1. **ISchedulable** - расписание
   - `Schedule(DateTime when, string locationId): bool`
   - `Cancel(string reason): bool`
   - `GetTimeSlot(): TimeSlot`

2. **IBillable** - биллирование
   - `CalculateCost(): decimal`
   - `GenerateInvoice(): string`

3. **IApprovable** - одобрение
   - `RequestApproval(string approverId): bool`
   - `Approve(string approverId, string comments): bool`
   - `Reject(string approverId, string reason): bool`
   - `GetApprovalStatus(): string`

4. **IDiagnosable** - диагностика
   - `Diagnose(string patientId): string`
   - `GetResults(): Dictionary<string, string>`

5. **ITreatable** - лечение
   - `Treat(string patientId): bool`
   - `GetTreatmentPlan(): string`

6. **IPrescribable** - рецепты
   - `Prescribe(string patientId, string medication): Prescription`
   - `ValidatePrescription(Prescription prescription): bool`

7. **IImagingCapable** - визуализация
   - `CaptureImage(string patientId, string bodyPart): bool`
   - `GetImageCount(): int`
   - `GenerateImagingReport(): string`

8. **IEmergency** - экстренные случаи
   - `SetPriority(int level): void`
   - `GetEmergencyLevel(): int`
   - `ActivateEmergencyProtocol(): bool`

9. **IPrioritized** - приоритизация
   - `Schedule(int priorityLevel): bool`
   - `GetPriority(): int`

10. **IMonitorable** - мониторинг
	- `StartMonitoring(string patientId): void`
	- `StopMonitoring(string patientId): void`
	- `GetCurrentReadings(): Dictionary<string, double>`

11. **IDocumentable** - документы
	- `AttachDocument(string documentId): bool`
	- `GetAttachedDocuments(): List<string>`

12. **INotifiable** - уведомления
	- `SendNotification(string message): void`
	- `GetPreferredChannels(): List<string>`

### Множественная реализация

1. **Patient** : ISchedulable, IBillable, INotifiable
   - Управление приёмами пациента
   - Расчёт стоимости процедур
   - Отправка уведомлений

2. **Surgery** : ISchedulable, IBillable, IApprovable, ITreatable, IDocumentable
   - Расписание операции
   - Расчёт стоимости (операция + анестезия)
   - Одобрение (требует хирургической бригады)
   - План лечения
   - Прикрепление хирургических отчётов

3. **Consultation** : ISchedulable, IBillable, IDiagnosable, IPrescribable, INotifiable
   - Расписание консультации
   - Стоимость консультации
   - Диагностика пациента
   - Выписка рецептов
   - Уведомления пациенту

4. **ICUBed** : ISchedulable, IBillable, IMonitorable, IApprovable, INotifiable
   - Номер кровати и текущий пациент
   - Расписание использования
   - Мониторинг жизненных показателей
   - Одобрение использования кровати
   - Уведомления о состоянии

### Явная реализация интерфейсов

**EmergencyProcedure** : ISchedulable, IPrioritized
- Оба интерфейса содержат метод `Schedule()` с разными сигнатурами
- **Явная реализация:**
  - `bool ISchedulable.Schedule(DateTime when, string locationId)` - немедленное назначение
  - `bool IPrioritized.Schedule(int priorityLevel)` - по приоритету

### Вспомогательные классы

1. **TimeSlot**
   - Хранит информацию о временном слоте
   - StartTime, EndTime, LocationId

2. **Prescription**
   - Хранит информацию о рецепте
   - PrescriptionId (автоген.), PatientId, Medication, DateIssued, DateExpires
   - Метод `IsValid()` для проверки актуальности

### Демонстрация (Demo_2_4_2)
- Создание объектов, реализующих различные интерфейсы
- Вызовы методов через интерфейсы
- Демонстрация множественной реализации
- Явная реализация конфликтующих методов в EmergencyProcedure

---

## Запуск

### Вызов из Program.cs
Добавлен вызов `Lab4Demo.Run()` в основной класс программы.

### Интерактивное меню
Lab4Demo.cs предоставляет интерактивное меню для выбора:
1. Задание 2.4.1 (Абстрактные классы)
2. Задание 2.4.2 (Интерфейсы)
3. Оба задания
0. Выход

---

## Принципы инкапсуляции

Реализованные принципы в коде:
1. **Скрытие деталей реализации** - защищённые поля (_id, _status, etc.)
2. **Контроль доступа** - методы доступа (Get*) для получения значений
3. **Абстракция** - абстрактные методы и свойства определяют контракт
4. **Полиморфизм** - переопределение методов в подклассах
5. **Template Method** - контроль последовательности вызовов
6. **Множественное наследование интерфейсов** - гибкое описание возможностей
7. **Явная реализация** - разрешение конфликтов при одноимённых методах

---

## Файлы

### Task_2_4_1
- MedicalEntity.cs - базовый абстрактный класс
- ClinicalDocument.cs - абстрактный класс для документов
- MedicalCertificate.cs - класс медицинского сертификата
- DischargeReport.cs - класс выписного отчёта
- SurgicalReport.cs - класс хирургического отчёта
- LabReport.cs - класс лабораторного отчёта
- Demo_2_4_1.cs - демонстрационный класс

### Task_2_4_2
- Interfaces.cs - определение всех интерфейсов
- SupportingClasses.cs - TimeSlot и Prescription
- Patient.cs - реализация множественных интерфейсов
- Surgery.cs - класс операции
- Consultation.cs - класс консультации
- ICUBed.cs - класс ICU кровати
- EmergencyProcedure.cs - явная реализация интерфейсов
- Demo_2_4_2.cs - демонстрационный класс

### Корневой уровень Lab4
- Lab4Demo.cs - главный демонстрационный класс с меню

---

## Версия
Вариант 2, Тема 4: Инкапсуляция
Дата создания: 10 декабря 2026 года
