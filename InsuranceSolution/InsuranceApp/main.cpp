#include <iostream>
#include "InsuranceFacade.h"

int main() {
    setlocale(LC_ALL, "Russian"); // Для отображения кириллицы в консоли VS

    // 1. Клиент создает объект Фасада
    InsuranceFacade insuranceCalculator;

    std::cout << "=== Система расчета страхового взноса ===" << std::endl;

    // 2. Клиент запрашивает расчет для Квартиры
    // (Площадь 60, 3 жильца, 2010 год, износ 10%, срок страхования 2 года)
    double cost1 = insuranceCalculator.calculateInsurance(
        "квартира", 60.0, 3, 2010, 10.0, 2
    );
    std::cout << "ИТОГО СТРАХОВОЙ ВЗНОС: " << cost1 << " руб.\n\n";

    // 3. Клиент запрашивает расчет для Коттеджа
    // (Площадь 200, 5 жильцов, 1995 год, износ 40%, срок страхования 1 год)
    double cost2 = insuranceCalculator.calculateInsurance(
        "коттедж", 200.0, 5, 1995, 40.0, 1
    );
    std::cout << "ИТОГО СТРАХОВОЙ ВЗНОС: " << cost2 << " руб.\n\n";

    return 0;
}