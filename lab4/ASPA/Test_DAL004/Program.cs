using DAL004;

using var repository = Repository.Create("Celebrities");

Print("start");
int del1 = Add("TestDel1");
int del2 = Add("TestDel2");
int upd1 = Add("TestUpd1");
int upd2 = Add("TestUpd2");
Save("add 4", 4);

if (!repository.delCelebrityById(del1) || !repository.delCelebrityById(del2))
    throw new Exception("Не удалось удалить тестовые записи");
if (repository.delCelebrityById(1000))
    throw new Exception("Удалена несуществующая запись");
Save("del 2", 2);

int first =
    repository.updCelebrityById(upd1, Person("Updated1")) ?? throw new Exception("Updated1");
int second =
    repository.updCelebrityById(upd2, Person("Updated2")) ?? throw new Exception("Updated2");
Console.WriteLine($"Id: {upd1} → {first}, {upd2} → {second}");
if (repository.updCelebrityById(1000, Person("Updated1000")) != null)
    throw new Exception("Обновлена несуществующая запись");
Save("upd 2", 2);

Celebrity Person(string name) => new(0, name, name, $"Photo/{name}.jpg");

int Add(string name) => repository.addCelebrity(Person(name)) ?? throw new Exception(name);

void Save(string label, int expected)
{
    if (repository.SaveChanges() != expected)
        throw new Exception($"Неверное число изменений: {label}");
    Print(label);
}

void Print(string label)
{
    Console.WriteLine($"--- {label} ---");
    foreach (var celebrity in repository.getAllCelebrities())
        Console.WriteLine(celebrity);
}
