List<int> nums = new List<int>() { 5, 4, 1, 2, 3, 2, 1 };
int count = 0;
int result = 0;
foreach (int item in nums)
{
    foreach (int temp in nums)
    {
        if(temp == item)
            count++;

    }
    if (count == 1)
        result = item;
        break;
}
Console.WriteLine(result);
