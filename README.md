# CooperativeProcurement

Учебная информационная система для автоматизации закупок потребительского кооператива. Проект объединяет многослойную архитектуру, REST API, JSON-хранилище, анализ кода, CI и модульные тесты.

## Структура
- `CooperativeProcurement.Core` — модели, интерфейс репозитория и бизнес-сервис.
- `CooperativeProcurement.Infrastructure` — реализация JSON-хранилища.
- `CooperativeProcurement.WebAPI` — REST API и Swagger.
- `CooperativeProcurement.Analyzers` — обход синтаксического дерева и анализ XML-комментариев.
- `CooperativeProcurement.Tests` — xUnit, Moq и FluentAssertions.

## Запуск
Нужен .NET 8 SDK.
```bash
dotnet restore CooperativeProcurement.sln
dotnet build CooperativeProcurement.sln
dotnet test CooperativeProcurement.sln
dotnet run --project CooperativeProcurement.WebAPI
```
Swagger в Development: `/swagger`. Основной маршрут: `/api/purchaseorders`.

## API
- `GET /api/purchaseorders` — список заказов.
- `GET /api/purchaseorders/{id}` — заказ по ID.
- `POST /api/purchaseorders` — создание заказа.
- `PUT /api/purchaseorders/{id}/status` — изменение статуса.
- `DELETE /api/purchaseorders/{id}` — удаление.
- `GET /api/purchaseorders/total` — сумма заказов.

Пример POST:
```json
{"supplierName":"ООО Ромашка","items":[{"name":"Молоко","quantity":10,"unitPrice":85.5}]}
```

## Анализатор
```bash
dotnet run --project CooperativeProcurement.Analyzers -- CooperativeProcurement.sln
```
В консоли можно выбрать синтаксическую или семантическую проверку XML-комментариев.

## Docker
```bash
docker build -t cooperativeprocurement:local .
docker run --rm -p 8080:8080 cooperativeprocurement:local
```

## CI
Workflow `.github/workflows/dotnet-build.yml` запускается при push и pull request в `main`, выполняет restore, build, test и проверку форматирования.

## Результаты инспекции кода

Проведена инспекция исходного кода проекта. Критических ошибок компиляции не обнаружено.

- Ошибок сборки: 0.
- Предупреждений анализатора: 77.
- Автоматизированных тестов: 24, все успешно пройдены.
- Покрытие кода: 92,3%.

Инспекция выполнена в рамках лабораторной работы № 6.
