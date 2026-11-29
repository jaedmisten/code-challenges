/*
 * 2026-11-28
 * Project Euler #10 - Summation of Primes
 * https://projecteuler.net/problem=10
 * The sum of the primes below 10 is 2 + 3 + 5 + 7 = 17.
 * Find the sum of all the primes below two million.
 */
int sum = 2;
for (int i = 3; i <= 2000000; i++)
{
    if (isPrime(i))
    {
        sum += i;
    }
}
Console.WriteLine(sum);

bool isPrime(int i)
{
    if (i % 2 == 0)
    {
        return false;
    }
    for (int j = 3; j < i; j = j + 2)
    {
        if (i % j == 0)
        {
            return false;
        }
    }

    return true;
}