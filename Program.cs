using System;
using System.Collections.Generic;

// 型別宣告區（必須在最上層）
enum Weekday { Sun, Mon, Tue, Wed, Thu, Fri, Sat }
struct Point { public int X; public int Y; }
class Student { public string Name; public int Age; }

// 主程式區
class Program
{
    static void Main()
    {
        // 範例 1: int 整數型別
        int age = 20; // 年齡
        Console.WriteLine($"age: {age}");

        // 範例 2: double 浮點型別
        double height = 175.5; // 身高
        Console.WriteLine($"height: {height}");

        // 範例 3: string 字串型別
        string name = "王小明"; // 姓名
        Console.WriteLine($"name: {name}");

        // 範例 4: bool 布林型別
        bool isStudent = true; // 是否為學生
        Console.WriteLine($"isStudent: {isStudent}");

        // 範例 5: char 字元型別
        char grade = 'A'; // 成績等級
        Console.WriteLine($"grade: {grade}");

        // 範例 6: long 長整數型別
        long population = 23000000; // 人口
        Console.WriteLine($"population: {population}");

        // 範例 7: short 短整數型別
        short temperature = -5; // 溫度
        Console.WriteLine($"temperature: {temperature}");

        // 範例 8: float 單精度浮點型別
        float pi = 3.14f; // 圓周率
        Console.WriteLine($"pi: {pi}");

        // 範例 9: uint 無符號整數型別
        uint score = 100; // 分數
        Console.WriteLine($"score: {score}");

        // 範例 10: ulong 無符號長整數型別
        ulong distance = 384400000; // 地球到月球距離
        Console.WriteLine($"distance: {distance}");

        // 範例 11: ushort 無符號短整數型別
        ushort year = 2024; // 年份
        Console.WriteLine($"year: {year}");

        // 範例 12: decimal 高精度浮點型別
        decimal price = 99.99m; // 價格
        Console.WriteLine($"price: {price}");

        // 範例 13: byte 位元組型別
        byte level = 255; // 等級
        Console.WriteLine($"level: {level}");

        // 範例 14: sbyte 有符號位元組型別
        sbyte change = -128; // 變化量
        Console.WriteLine($"change: {change}");

        // 範例 15: object 物件型別
        object obj = "Hello"; // 任意物件
        Console.WriteLine($"obj: {obj}");

        // 範例 16: var 型別自動推斷
        var city = "台北"; // 城市
        Console.WriteLine($"city: {city}");

        // 範例 17: const 常數
        const double G = 9.8; // 重力加速度
        Console.WriteLine($"G: {G}");

        // 範例 18: nullable int
        int? optionalAge = null; // 可空整數
        Console.WriteLine($"optionalAge: {optionalAge}");

        // 範例 19: 陣列 int[]
        int[] scores = { 80, 90, 100 };
        Console.WriteLine($"scores[0]: {scores[0]}");

        // 範例 20: List<string> 字串清單
        var fruits = new List<string> { "蘋果", "香蕉", "葡萄" };
        Console.WriteLine($"fruits[1]: {fruits[1]}");

        // 範例 21: Dictionary<string, int> 字典
        var dict = new Dictionary<string, int> { { "apple", 5 }, { "banana", 3 } };
        Console.WriteLine($"dict['apple']: {dict["apple"]}");

        // 範例 22: DateTime 日期時間
        DateTime now = DateTime.Now;
        Console.WriteLine($"now: {now}");

        // 範例 23: TimeSpan 時間間隔
        TimeSpan span = TimeSpan.FromMinutes(30);
        Console.WriteLine($"span: {span}");

        // 範例 24: enum 列舉型別
        Weekday today = Weekday.Mon;
        Console.WriteLine($"today: {today}");

        // 範例 25: Tuple 元組型別
        var tuple = (1, "one", true);
        Console.WriteLine($"tuple: {tuple.Item2}");

        // 範例 26: struct 結構型別
        Point p = new Point { X = 3, Y = 4 };
        Console.WriteLine($"Point: ({p.X},{p.Y})");

        // 範例 27: class 類別型別
        Student s = new Student { Name = "小華", Age = 18 };
        Console.WriteLine($"Student: {s.Name}, {s.Age}");

        // 範例 28: bool? 可空布林型別
        bool? isOpen = null;
        Console.WriteLine($"isOpen: {isOpen}");

        // 範例 29: char[] 字元陣列
        char[] letters = { 'A', 'B', 'C' };
        Console.WriteLine($"letters[2]: {letters[2]}");

        // 範例 30: double[] 浮點數陣列
        double[] weights = { 60.5, 70.2 };
        Console.WriteLine($"weights[1]: {weights[1]}");

        // 範例 31: string? 可空字串型別
        string? nickname = null;
        Console.WriteLine($"nickname: {nickname}");

        // 範例 32: Stack<int> 堆疊
        var stack = new Stack<int>();
        stack.Push(1);
        Console.WriteLine($"stack.Peek(): {stack.Peek()}");

        // 範例 33: Queue<string> 佇列
        var queue = new Queue<string>();
        queue.Enqueue("A");
        Console.WriteLine($"queue.Peek(): {queue.Peek()}");

        // 範例 34: HashSet<int> 集合
        var set = new HashSet<int> { 1, 2, 3 };
        Console.WriteLine($"set.Contains(2): {set.Contains(2)}");

        // 範例 35: Guid 唯一識別碼
        Guid guid = Guid.NewGuid();
        Console.WriteLine($"guid: {guid}");

        // 範例 36: dynamic 動態型別
        dynamic dyn = "Hello";
        Console.WriteLine($"dyn: {dyn}");

        // 範例 37: 複合型別 (匿名型別)
        var anon = new { Id = 1, Name = "匿名" };
        Console.WriteLine($"anon.Name: {anon.Name}");

        // 範例 38: 複合型別 (陣列的陣列)
        int[][] jagged = new int[2][];
        jagged[0] = new int[] { 1, 2 };
        Console.WriteLine($"jagged[0][1]: {jagged[0][1]}");

        // 範例 39: 複合型別 (List 的 List)
        var listOfLists = new List<List<int>> { new List<int> { 1, 2 } };
        Console.WriteLine($"listOfLists[0][1]: {listOfLists[0][1]}");

        // 範例 40: 複合型別 (Dictionary 的 List)
        var dictList = new Dictionary<string, List<int>> { { "A", new List<int> { 1, 2 } } };
        Console.WriteLine($"dictList['A'][1]: {dictList["A"][1]}");

        // 範例 41: 複合型別 (List 的 Dictionary)
        var listDict = new List<Dictionary<string, int>> { new Dictionary<string, int> { { "B", 2 } } };
        Console.WriteLine($"listDict[0]['B']: {listDict[0]["B"]}");

        // 範例 42: 複合型別 (Tuple 的 List)
        var tupleList = new List<(int, string)> { (1, "A") };
        Console.WriteLine($"tupleList[0].Item2: {tupleList[0].Item2}");

        // 範例 43: 複合型別 (List 的 Tuple)
        var listTuple = (new List<int> { 1, 2 }, "B");
        Console.WriteLine($"listTuple.Item1[1]: {listTuple.Item1[1]}");

        // 範例 44: 複合型別 (Dictionary 的 Tuple)
        var dictTuple = new Dictionary<string, (int, string)> { { "C", (3, "C") } };
        Console.WriteLine($"dictTuple['C'].Item2: {dictTuple["C"].Item2}");

        // 範例 45: 複合型別 (Tuple 的 Dictionary)
        var tupleDict = (new Dictionary<string, int> { { "D", 4 } }, "D");
        Console.WriteLine($"tupleDict.Item1['D']: {tupleDict.Item1["D"]}");

        // 範例 46: 複合型別 (List 的 struct)
        var pointList = new List<Point> { new Point { X = 5, Y = 6 } };
        Console.WriteLine($"pointList[0].X: {pointList[0].X}");

        // 範例 47: 複合型別 (List 的 class)
        var studentList = new List<Student> { new Student { Name = "小美", Age = 19 } };
        Console.WriteLine($"studentList[0].Name: {studentList[0].Name}");

        // 範例 48: 複合型別 (Dictionary 的 struct)
        var dictPoint = new Dictionary<string, Point> { { "P", new Point { X = 7, Y = 8 } } };
        Console.WriteLine($"dictPoint['P'].Y: {dictPoint["P"].Y}");

        // 範例 49: 複合型別 (Dictionary 的 class)
        var dictStudent2 = new Dictionary<string, Student> { { "S", new Student { Name = "小強", Age = 20 } } };
        Console.WriteLine($"dictStudent2['S'].Age: {dictStudent2["S"].Age}");

        // 範例 50: 複合型別 (List 的 enum)
        var weekdayList = new List<Weekday> { Weekday.Fri, Weekday.Sat };
        Console.WriteLine($"weekdayList[1]: {weekdayList[1]}");
    }
}
