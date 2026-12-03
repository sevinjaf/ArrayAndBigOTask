// 1. Verilmiş Array-in elementlərinin cəmini ekrana çap edin
int[] arr1 = { 10, 20, 30, 40 };
int sum1 = 0;
for (int i = 0; i < arr1.Length; i++)
{
    sum1 += arr1[i];
}
Console.WriteLine("1) Elementlerin cemi: " + sum1);

// 2. Verilmiş int Array-in ən böyük dəyərə sahib elementini tapın
int[] arr2 = { 14, 67, 23, 89, 5 };
int max2 = arr2[0];
for (int i = 1; i < arr2.Length; i++)
{
    if (arr2[i] > max2)
    {
        max2 = arr2[i];
    }
}
Console.WriteLine("2) En boyuk element: " + max2);

// 3. Verilmiş Array-in ilk və son elementlərinin cəmini tapın
int[] arr3 = { 12, 45, 78, 33 };
int firstLastSum = arr3[0] + arr3[arr3.Length - 1];
Console.WriteLine("3) Ilk ve son elementlerin cemi: " + firstLastSum);

// 4. Verilmiş müsbət tam n ədədinin 2-nin qüvvəti olub-olmamasını tapın (Big O: O(log n))
int n4 = 16;
int temp4 = n4;
while (temp4 > 1 && temp4 % 2 == 0)
{
    temp4 /= 2;
}
Console.WriteLine(temp4 == 1 ? $"4) {n4} 2-nin quvvetidir" : $"4) {n4} 2-nin quvveti deyil");

// 5. Verilmiş n tam ədədinin neçə mərtəbəli olduğunu tapın
int n5 = 23452;
int countDigits = 0;
int temp5 = Math.Abs(n5);
if (temp5 == 0) countDigits = 1;
while (temp5 > 0)
{
    temp5 /= 10;
    countDigits++;
}
Console.WriteLine($"5) {n5} ededinin mertebe sayi: {countDigits}");

// 6 (A). Artan sıra ilə düzülmüş array-də n ədədinin indexini tapan alqoritm (Binary Search - O(log n))
int[] sortedArr = { 10, 20, 30, 40, 50, 60, 70 };
int target = 50;
int left = 0, right = sortedArr.Length - 1;
int foundIndex = -1;

while (left <= right)
{
    int mid = left + (right - left) / 2;
    if (sortedArr[mid] == target)
    {
        foundIndex = mid;
        break;
    }
    else if (sortedArr[mid] < target)
    {
        left = mid + 1;
    }
    else
    {
        right = mid - 1;
    }
}
Console.WriteLine($"6a) {target} ededinin indexi: {foundIndex}");

// 6 (B). Tam ədədlər ardıcıllığının hər bir mənfi olmayan elementini 2 vahid artırın
int[] arr6b = { -5, 0, 3, -2, 8 };
Console.Write("6b) Menfi olmayanlar +2: ");
for (int i = 0; i < arr6b.Length; i++)
{
    if (arr6b[i] >= 0)
    {
        arr6b[i] += 2;
    }
    Console.Write(arr6b[i] + " ");
}
Console.WriteLine();

// 7. Verilmiş array-da müəyyən bir elementin neçə dəfə təkrarlandığını tapın
int[] arr7 = { 1, 2, 3, 2, 4, 2 };
int searchNum = 2;
int repeatCount = 0;
for (int i = 0; i < arr7.Length; i++)
{
    if (arr7[i] == searchNum)
    {
        repeatCount++;
    }
}
Console.WriteLine($"7) {searchNum} ededinin tekrar sayi: {repeatCount}");

// 8. Verilmiş array-ı tərsinə çap edin
int[] arr8 = { 1, 2, 3, 4 };
Console.Write("8) Tersine cap: ");
for (int i = arr8.Length - 1; i >= 0; i--)
{
    Console.Write(arr8[i] + " ");
}
Console.WriteLine();

// 9. Verilmiş massivin ən kiçik elementini çıxışa verən proqram yazın
int[] arr9 = { 34, 12, 7, 56, 19 };
int min9 = arr9[0];
for (int i = 1; i < arr9.Length; i++)
{
    if (arr9[i] < min9)
    {
        min9 = arr9[i];
    }
}
Console.WriteLine("9) En kicik element: " + min9);