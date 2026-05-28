# Iteration 2 Plan (Lab 35) - Library Management System

**Дата початку:** 29.05.2026  
**Гілка:** `lab35-business-and-persistence`

## Вибрані сценарії для реалізації
- Видача книги (Create Loan)
- Повернення книги (Return Book)
- Розрахунок штрафу за прострочення
- Перегляд активних позик
- Пошук книг + аналітика

## Класи, що залишаються без змін
- Book, Member (базова структура з Lab 34)

## Нові/змінені компоненти
- Loan entity + business rules
- LoanService
- JsonDataStore + repositories
- FineCalculator Strategy

## Точки розширення
- Strategy (IFineCalculator) — легко додати нові правила штрафів
- Repository pattern + IDataStore

## Ризики
- Обробка concurrency при роботі з файлами
- Збереження інваріантів Loan
- Тестування persistence layer

## План
1. Persistence (JSON)
2. Бізнес-логіка + 5+ правил
3. Strategy pattern
4. LINQ запити (4+)
5. Розширене меню
6. Тести (12+)
