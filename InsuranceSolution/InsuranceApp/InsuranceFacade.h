
#include "Property.h"
#include "Properties.h"
#include <memory>
#include <iostream>
#include <string>

class InsuranceFacade {
public:
    // Единый метод для клиента. 
    // ВАЖНО: имена параметров здесь должны ТОЧНО совпадать с теми, что используются внутри!
    double calculateInsurance(
        const std::string& type,
        double area,            // <--- используется ниже
        int residents,          // <--- используется ниже
        int yearBuilt,          // <--- используется ниже
        double wear,            // <--- используется ниже
        int insuranceTermYears) // <--- используется ниже
    {
        std::unique_ptr<Property> property;

        // Фасад сам решает, какой класс создать
        if (type == "квартира" || type == "apartment") {
            property = std::make_unique<Apartment>(area, residents, yearBuilt, wear);
        }
        else if (type == "таун-хаус" || type == "townhouse") {
            property = std::make_unique<Townhouse>(area, residents, yearBuilt, wear);
        }
        else if (type == "коттедж" || type == "cottage") {
            property = std::make_unique<Cottage>(area, residents, yearBuilt, wear);
        }
        else {
            std::cout << "[Ошибка Фасада] Неизвестный тип недвижимости!" << std::endl;
            return 0.0;
        }

        double baseRate = property->calculateBaseRate();

        // Надбавка за износ
        double wearMultiplier = 1.0 + (wear / 100.0);

        // Итоговая стоимость за весь срок страхования
        double totalInsurance = baseRate * wearMultiplier * insuranceTermYears;

        // Выводим отчёт
        std::cout << "--- Отчет по страхованию ---" << std::endl;
        std::cout << "Тип: " << property->getTypeName() << std::endl;
        std::cout << "Площадь: " << area << " кв.м., Проживает: " << residents << " чел." << std::endl;
        std::cout << "Износ здания: " << wear << "%" << std::endl;
        std::cout << "Срок страхования: " << insuranceTermYears << " лет" << std::endl;

        return totalInsurance;
    }
};