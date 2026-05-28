# Iteration 2 Report (Lab 35)

## Виконані Use Cases
1. Видача книги (BorrowBook)
2. Повернення книги з розрахунком штрафу
3. Перегляд активних позик + статистика

## Бізнес-правила (5+)
1. Книгу можна видати тільки якщо вона доступна.
2. Максимальний термін позики — 14 днів.
3. Штраф 5 грн/день за прострочення.
4. Неможливо повернути вже повернуту книгу.
5. Fine не може бути від'ємним.

## Використані патерни
- **Strategy** — IFineCalculator (StandardFineCalculator) — дозволяє легко додати ProgressiveFineCalculator або StudentDiscountCalculator у майбутньому.

## LINQ Запити (приклади)
- Active loans
- Overdue loans
- Most borrowed books (group by)
- Statistics

## Зміни
- Додано persistence layer
- Додано бізнес-сервіс
- Додано Strategy pattern

Готовий до Lab 36.
