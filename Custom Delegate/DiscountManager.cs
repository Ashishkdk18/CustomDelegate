using System;

// Part 1: Calculate delegate
public delegate int Calculate(int a, int b);

// Part 2: DiscountStrategy delegate
public delegate double DiscountStrategy(double price);

// Discount-related methods in a separate class
public class DiscountManager
{
    public static double FestivalDiscount(double price) => price * 0.80; // 20% off
    public static double SeasonalDiscount(double price) => price * 0.90; // 10% off
    public static double NoDiscount(double price) => price;              // no discount

    // 2.1: CalculateFinalPrice method
    public static double CalculateFinalPrice(double originalPrice, DiscountStrategy strategy)
    {
        return strategy(originalPrice);
    }
}