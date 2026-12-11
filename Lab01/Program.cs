string myName = "Мещеров Дамир";
string groupName = "СИП-254";
int courseNumber = 2;
double averageGrade = 4.4;
bool isBudget = false;

Console.WriteLine("Знакомство");
Console.WriteLine($"Студент: {myName}");
Console.WriteLine($"Группа: {groupName}");
Console.WriteLine($"Курс: {courseNumber}");
Console.WriteLine($"Средний балл: {averageGrade}");
Console.WriteLine($"Бюджетное место: {isBudget}");

// Здесь рассчитывается площадь комнаты для определения количества материалов.
Console.WriteLine();
Console.WriteLine("Ремонт: комната");

double roomWidth = 3.5;
double roomLength = 4.2;

double roomArea = roomWidth * roomLength;
double roomPerimeter = (roomWidth + roomLength) * 2;

Console.WriteLine($"Ширина: {roomWidth} м, длина: {roomLength} м");
Console.WriteLine($"Площадь: {roomArea} кв.м");
Console.WriteLine($"Периметр: {roomPerimeter} м");

// Рассчитываем стоимость ноутбука с учётом процентной ставки.
Console.WriteLine();
Console.WriteLine("Покупка ноутбука в рассрочку");

int laptopPrice = 65000;
int monthsCount = 12;
double interestRate = 0.08;

double totalWithInterest = laptopPrice * (1 + interestRate);
double monthlyPayment = totalWithInterest / monthsCount;

Console.WriteLine($"Цена ноутбука: {laptopPrice} руб.");
Console.WriteLine($"Итого с процентами: {totalWithInterest} руб.");
Console.WriteLine($"Платёж в месяц: {monthlyPayment} руб.");

// Константа хранит фиксированную ставку НДС.
Console.WriteLine();
Console.WriteLine("Внимание: деление int");

int totalStudents = 25;
int groupsCount = 4;

int studentsPerGroupWrong = totalStudents / groupsCount;
double studentsPerGroupCorrect = (double)totalStudents / groupsCount;

Console.WriteLine($"25 / 4 как int: {studentsPerGroupWrong}");
Console.WriteLine($"25 / 4 как double: {studentsPerGroupCorrect}");

Console.WriteLine();
Console.WriteLine("Способы собрать строку");

string firstName = "Дамир";
string lastName = "Крутых";

// Способ 1: конкатенация через +
string fullNameConcat = firstName + " " + lastName;

// Способ 2: интерполяция
string fullNameInterp = $"{firstName} {lastName}";

// Способ 3: метод string.Concat
string fullNameConcatMethod = string.Concat(firstName, " ", lastName);

Console.WriteLine(fullNameConcat);
Console.WriteLine(fullNameInterp);
Console.WriteLine(fullNameConcatMethod);

Console.WriteLine($"Все три строки равны: {fullNameConcat == fullNameInterp && fullNameInterp == fullNameConcatMethod}");

Console.WriteLine();
Console.WriteLine("Константы");

const double VatRate = 0.20;
const string CollegeName = "ВФ ВолГУ";

double productPrice = 1000;
double priceWithVat = productPrice * (1 + VatRate);

Console.WriteLine($"Учебное заведение: {CollegeName}");
Console.WriteLine($"Цена без НДС: {productPrice}, с НДС ({VatRate:P0}): {priceWithVat}");

Console.WriteLine();
Console.WriteLine("Финансовый расчёт");

int scholarship = 5000;
int monthlyExpenses = 3500;

const int MonthsInSemester = 4;

int moneyLeft = scholarship - monthlyExpenses;
int semesterMoney = moneyLeft * MonthsInSemester;

Console.WriteLine($"Стипендия: {scholarship} руб.");
Console.WriteLine($"Расходы: {monthlyExpenses} руб.");
Console.WriteLine($"Остаток за месяц: {moneyLeft} руб.");
Console.WriteLine($"Остаток за семестр: {semesterMoney} руб.");

Console.WriteLine();
Console.WriteLine("Расчёт учебных занятий");

int totalMinutes = 500;
int minutesPerLesson = 45;

int fullLessons = totalMinutes / minutesPerLesson;
int remainingMinutes = totalMinutes % minutesPerLesson;

Console.WriteLine($"{totalMinutes} минут = {fullLessons} полных занятий + {remainingMinutes} минут.");
