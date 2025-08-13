using UnityEngine;
using System.Numerics;

public class ElGamalEncryption : MonoBehaviour
{
    // Параметри алгоритму
    [Header("Параметри")]
    public BigInteger p = 37;  // Просте число
    public BigInteger g = 47;  // Генератор групи (47 mod 37 = 10)
    public BigInteger e;       // Відкритий ключ (g^x mod p)
    private BigInteger x = 19; // Закритий ключ (1 < x < p-1)

    private void Awake()
    {
        // Обчислення відкритого ключа y = g^x mod p
        e = BigInteger.ModPow(g, x, p);

        // Повідомлення для шифрування (кількість літер у прізвищі)
        BigInteger message = 10;

        // === Шифрування ===
        // 1. Вибрати сесійний ключ k (взаємно простий з p-1 = 36)
        BigInteger k = 7; // Наприклад, 7 (бо НСД(7, 36) = 1)

        // 2. Обчислити c1 = g^k mod p
        BigInteger c1 = BigInteger.ModPow(g, k, p);

        // 3. Обчислити c2 = (message * y^k) mod p
        BigInteger c2 = (message * BigInteger.ModPow(e, k, p)) % p;

        Debug.Log($"Зашифровано: c1={c1}, c2={c2}");

        // === Дешифрування ===
        // 1. Обчислити спільний секрет s = c1^x mod p
        BigInteger s = BigInteger.ModPow(c1, x, p);

        // 2. Знайти обернений елемент до s за модулем p
        BigInteger sInverse = BigInteger.ModPow(s, p - 2, p); // Мала теорема Ферма

        // 3. Отримати повідомлення: m = (c2 * sInverse) mod p
        BigInteger decrypted = (c2 * sInverse) % p;

        Debug.Log($"Дешифровано: {decrypted}");
    }
}