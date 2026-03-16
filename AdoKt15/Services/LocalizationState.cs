namespace AdoKt15.Services;

public class LocalizationState
{
	private readonly Dictionary<string, (string En, string Ru)> _translations = new()
	{
		["Home"] = ("Home", "Главная"),
		["RandomDetail"] = ("Random Detail", "Случайная деталь"),
		["Products"] = ("Products", "Продукты"),
		["ProductsOfSomething"] = ("Products of Something", "Продукты категории Something"),
		["CurrentUrl"] = ("Current url", "Текущий url"),
		["SwitchToRussian"] = ("RU", "EN"),
		["Student"] = ("Student", "Студент"),
		["Name"] = ("Name", "Имя"),
		["Age"] = ("Age", "Возраст"),
		["Increase"] = ("Increase", "Увеличить"),
		["Reset"] = ("Reset", "Сбросить"),
		["Details"] = ("Details", "Детали"),
		["DetailsOf"] = ("Details of", "Детали"),
		["ProductsOf"] = ("Products of", "Продукты категории"),
	};

	public event Action? OnChange;

	private string CurrentLanguage { get; set; } = "en";

	public string this[string key]
	{
		get
		{
			if (!_translations.TryGetValue(key, out var value))
			{
				return key;
			}

			return CurrentLanguage == "ru" ? value.Ru : value.En;
		}
	}

	public void ToggleLanguage()
	{
		CurrentLanguage = CurrentLanguage == "en" ? "ru" : "en";
		OnChange?.Invoke();
	}
}
