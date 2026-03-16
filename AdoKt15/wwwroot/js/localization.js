window.adoLocalization = {
    getLanguage: function () {
        const language = window.localStorage.getItem("ado-language") || "en";
        document.documentElement.lang = language;
        return language;
    },
    setLanguage: function (language) {
        const normalizedLanguage = language === "ru" ? "ru" : "en";
        window.localStorage.setItem("ado-language", normalizedLanguage);
        document.documentElement.lang = normalizedLanguage;
    }
};
