#pragma once
#include "Property.h"

// 1. Квартира
class Apartment : public Property {
public:
    Apartment(double area, int residents, int year, double wear)
        : Property(area, residents, year, wear) {
    }

    double calculateBaseRate() const override {
        // Базовая ставка: площадь * коэффициент + надбавка за жильцов
        return (area * 150.0) + (residents * 500.0);
    }

    std::string getTypeName() const override { return "Квартира"; }
};

// 2. Таун-хаус
class Townhouse : public Property {
public:
    Townhouse(double area, int residents, int year, double wear)
        : Property(area, residents, year, wear) {
    }

    double calculateBaseRate() const override {
        // Таун-хаус дороже квартиры
        return (area * 200.0) + (residents * 700.0);
    }

    std::string getTypeName() const override { return "Таун-хаус"; }
};

// 3. Коттедж
class Cottage : public Property {
public:
    Cottage(double area, int residents, int year, double wear)
        : Property(area, residents, year, wear) {
    }

    double calculateBaseRate() const override {
        // Коттедж самый дорогой
        return (area * 300.0) + (residents * 1000.0);
    }

    std::string getTypeName() const override { return "Коттедж"; }
}; 
