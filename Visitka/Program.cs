
Console.WriteLine("      ВИЗИТНАЯ КАРТОЧКА СТУДЕНТА");

// Основная информация о студенте
string fullName = "Мещеров Дамир";
string group = "ИСП-254";
string specialty = "09.02.07";

int course = 2;
int grade1 = 4;
int grade2 = 5;
int grade3 = 4;

double averageGrade = (grade1 + grade2 + grade3) / 3.0;

bool isBudget = true;

const double scholarshipGrade = 4.0;

// Выводим информацию о студенте
Console.WriteLine($"ФИО: {fullName}");
Console.WriteLine($"Группа: {group}");
Console.WriteLine($"Курс: {course}");
Console.WriteLine($"Специальность: {specialty}");

// Выводим результаты расчётов
Console.WriteLine($"Средний балл за 3 работы: {averageGrade:F2}");
Console.WriteLine($"Стипендия положена: {averageGrade >= scholarshipGrade}");
Console.WriteLine($"Бюджетное место: {isBudget}");

// Завершаем программу
Console.WriteLine("          КОНЕЦ ВИЗИТКИ");
