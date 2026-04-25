using System;

namespace WinFormsApp1
{
    internal class Country
    {
        string country;
        int athletes, medals, rank, gold;
        public Country(string country, int athletes, int medals, int rank, int gold)
        {
            this.country = country;
            this.athletes = athletes;
            this.medals = medals;
            this.rank = rank;
            this.gold = gold;
        }
        public string GetInfo()
        {
            return $"Country: {country}, Athletes: {athletes}, Medals: {medals}, Rank: {rank}, Gold medals: {gold}";
        }
    }
}