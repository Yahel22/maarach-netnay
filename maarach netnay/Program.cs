
//#region 1
//static int[] input(int N)
//{
//    int[] originalarray = new int[N];
//    for (int i = 0; i < N; i++)
//    {
//        Console.Write($"Enter A number {i + 1}: ");
//        originalarray[i] = int.Parse(Console.ReadLine());

//    }
//    return originalarray;

//}

//static int Zugim(int[] originalarray)
//{
//    int count = 0;
//    for (int i = 0; i < originalarray.Length; i++)
//    {
//        if (originalarray[i] % 2 == 0)
//        {
//            count++;
//        }
//    }
//    return count;
//}

//static int[] MaarachZogim(int[] originalarray)
//{
//    int[] zugim = new int[Zugim(originalarray)];
//    int j = 0;
//    for (int i = 0; i < zugim.Length; i++)
//    {
//        if (originalarray[i] % 2 == 0)
//        {
//            zugim[j] = i;
//            j++;
//        }
//    }
//    return zugim;
//}


//static int SHlili(int[] ARR)
//{
//    int count = 0;
//    for (int i = 0; i < ARR.Length; i++)
//    {
//        if (ARR[i] < 0)
//        {
//            count++;
//        }
//    }
//    return count;
//}

//static int[] MaarachShlili(int[] originalarray)
//{
//    int[] shlili = new int[SHlili(originalarray)];
//    int j = 0;
//    for (int i = 0; i < originalarray.Length; i++)
//    {
//        if (originalarray[i] < 0)
//        {
//            shlili[j] = originalarray[i];
//            j++;
//        }
//    }
//    return shlili;



//}

//Console.Write("Enter the size of the array: ");
//int N = int.Parse(Console.ReadLine());
//int[] originalarray = input(N);
//MaarachZogim(originalarray);
//MaarachShlili(originalarray);

//#endregion


//#region 2
//static int[] Combied(int[] A, int[] B)
//{
//    int CountMeshutafim = 0;
//    for (int i = 0; i < A.Length; i++)
//    {
//        for (int j = 0; j < B.Length; j++)
//        {
//            if (A[i] == B[j])
//            {
//                CountMeshutafim++;
//            }
//        }
//    }
//    int[] Meshutafim = new int[CountMeshutafim];
//    int k = 0;
//    for (int i = 0; i < A.Length; i++)
//    {
//        for (int j = 0; j < B.Length; j++)
//        {
//            if (A[i] == B[j])
//            {
//                Meshutafim[k] = A[i];
//                k++;
//            }
//        }
//    }
//    return Meshutafim;
//}

//Console.Write("Enter the size of the first array: ");
//int N1 = int.Parse(Console.ReadLine());
//int[] A = new int[N1];
//Console.WriteLine("Enter the size of the second array:");
//int N2 = int.Parse(Console.ReadLine());
//int[] B = new int[N2];
//for (int i = 0; i < N1; i++)
//{
//    Console.Write($"Enter element {i + 1} of the first array: ");
//    A[i] = int.Parse(Console.ReadLine());
//}
//for (int i = 0; i < N2; i++)
//{
//    Console.Write($"Enter element {i + 1} of the second array: ");
//    B[i] = int.Parse(Console.ReadLine());
//}
//Combied(A, B);
//for (int i = 0; i < Combied(A, B).Length; i++)
//{
//    Console.WriteLine($"The  element {i + 1} is: {Combied(A, B)[i]}");
//}

//#endregion

#region 3
static void input(int[] arr)
{
    for (int i = 0; i < arr.Length; i++)
    {
        Console.WriteLine($"enter {i + 1} number");
        arr[i] = int.Parse(Console.ReadLine());
    }
}
static int flawers(int[] arr)
{
    int two = 0;
    for (int i = 0; i < arr.Length; i++)
        if (arr[i] / 100 == 2)
            two++;
    return two;
}
static int[] sheni(int[] arr)
{
    int[] Shtayim = new int[flawers(arr)];
    int j = 0;
    for (int i = 0; i < arr.Length; i++)
        if (arr[i] / 100 == 2)
        {
            Shtayim[j] = arr[i];
            arr[i] = 0;
            j++;
        }
    return Shtayim;
}
int[] arr = new int[8];
input(arr);
int[] Shtayim = sheni(arr);
for (int i = 0; i < arr.Length; i++)
    Console.WriteLine(arr[i]);
for (int j = 0; j < Shtayim.Length; j++)
    Console.WriteLine(Shtayim[j]);
#endregion














