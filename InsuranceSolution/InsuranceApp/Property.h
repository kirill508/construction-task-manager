#pragma once
#include <string>
#include <iostream>

// Базовый класс для всех типов недвижимости
class Property {
protected:
    double area;            // жилплощадь (м²)
    int residents;          // число проживающих
    int yearBuilt;          // год постройки
    double wearPercentage;  // износ здания (%)

public:
    Property(double area, int residents, int yearBuilt, double wear)
        : area(area), residents(residents), yearBuilt(yearBuilt), wearPercentage(wear) {
    }

    virtual ~Property() = default;

    // Чисто виртуальный метод для расчета базовой стоимости (каждый класс считает по-своему)
    virtual double calculateBaseRate() const = 0;

    // Виртуальный метод для вывода информации
    virtual std::string getTypeName() const = 0;
};