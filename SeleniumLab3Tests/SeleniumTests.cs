using OpenQA.Selenium;
using OpenQA.Selenium.Chrome;
using OpenQA.Selenium.Support.UI;
using Xunit;

namespace SeleniumLab3Tests;

public class SeleniumTests : IDisposable
{
    private readonly IWebDriver _driver;

    public SeleniumTests()
    {
        var options = new ChromeOptions();
        options.AddArgument("--start-maximized");

        _driver = new ChromeDriver(options);
    }

    public void Dispose()
    {
        _driver.Quit();
        _driver.Dispose();
    }

    /// <summary>
    /// Перевіряє відкриття головної сторінки тестового сайту.
    /// </summary>
    [Fact]
    public void Checkboxes_FirstCheckbox_Click_ChangesState()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/checkboxes");

        var checkboxes = _driver.FindElements(
            By.CssSelector("input[type='checkbox']"));

        var firstCheckbox = checkboxes[0];

        // Act
        firstCheckbox.Click();

        // Assert
        Assert.True(firstCheckbox.Selected);
    }
    /// <summary>
    /// Перевіряє додавання та видалення кнопки на сторінці.
    /// </summary>
    [Fact]
    public void AddRemoveElements_AddAndRemoveButton_WorksCorrectly()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/add_remove_elements/");

        var addButton = _driver.FindElement(
            By.XPath("//button[text()='Add Element']"));

        // Act
        addButton.Click();

        // Assert
        var deleteButton = _driver.FindElement(
            By.ClassName("added-manually"));

        Assert.NotNull(deleteButton);

        // Act
        deleteButton.Click();

        // Assert
        var deleteButtons = _driver.FindElements(
            By.ClassName("added-manually"));

        Assert.Empty(deleteButtons);
    }
    /// <summary>
    /// Перевіряє вибір пункту у випадаючому списку.
    /// </summary>
    [Fact]
    public void Dropdown_SelectOptionTwo_OptionIsSelected()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/dropdown");

        var dropdownElement = _driver.FindElement(
            By.Id("dropdown"));

        var dropdown = new OpenQA.Selenium.Support.UI.SelectElement(
            dropdownElement);

        // Act
        dropdown.SelectByValue("2");

        // Assert
        Assert.Equal("Option 2", dropdown.SelectedOption.Text);
    }
    /// <summary>
    /// Перевіряє введення числового значення в поле.
    /// </summary>
    [Fact]
    public void Inputs_EnterNumber_ValueIsSaved()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/inputs");

        var input = _driver.FindElement(
            By.CssSelector("input[type='number']"));

        const string expectedValue = "12345";

        // Act
        input.SendKeys(expectedValue);

        // Assert
        Assert.Equal(expectedValue, input.GetAttribute("value"));
    }
    /// <summary>
    /// Перевіряє сторінку успішного статус-коду 200.
    /// </summary>
    [Fact]
    public void StatusCodes_Open200Page_DisplaysCorrectStatus()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/status_codes/200");

        // Act
        var pageText = _driver.FindElement(
            By.TagName("body")).Text;

        // Assert
        Assert.Contains("200", pageText);
    }
    /// <summary>
    /// Перевіряє доступ до вкладених фреймів і текст усередині них.
    /// </summary>
    [Fact]
    public void NestedFrames_AllFramesContainExpectedText()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/nested_frames");

        // Act and Assert: верхній лівий фрейм
        _driver.SwitchTo().Frame("frame-top");
        _driver.SwitchTo().Frame("frame-left");

        var leftText = _driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("LEFT", leftText);

        // Повернення до верхнього фрейму
        _driver.SwitchTo().ParentFrame();

        // Перевірка середнього фрейму
        _driver.SwitchTo().Frame("frame-middle");

        var middleText = _driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("MIDDLE", middleText);

        // Повернення до верхнього фрейму
        _driver.SwitchTo().ParentFrame();

        // Перевірка правого фрейму
        _driver.SwitchTo().Frame("frame-right");

        var rightText = _driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("RIGHT", rightText);

        // Повернення до головної сторінки
        _driver.SwitchTo().DefaultContent();

        // Перевірка нижнього фрейму
        _driver.SwitchTo().Frame("frame-bottom");

        var bottomText = _driver.FindElement(By.TagName("body")).Text;

        Assert.Contains("BOTTOM", bottomText);

        // Після роботи з фреймами повертаємося на головну сторінку
        _driver.SwitchTo().DefaultContent();
    }
    /// <summary>
    /// Перевіряє успішну авторизацію користувача.
    /// </summary>
    [Fact]
    public void FormAuthentication_ValidCredentials_OpenSecureArea()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/login");

        var username = _driver.FindElement(By.Id("username"));
        var password = _driver.FindElement(By.Id("password"));
        var loginButton = _driver.FindElement(
            By.CssSelector("button[type='submit']"));

        // Act
        username.SendKeys("tomsmith");
        password.SendKeys("SuperSecretPassword!");
        loginButton.Click();

        // Assert
        var wait = new WebDriverWait(
    _driver,
    TimeSpan.FromSeconds(10));

        wait.Until(driver =>
            driver.Url.Contains("/secure"));

        var flashMessage = wait.Until(driver =>
        {
            var elements = driver.FindElements(
                By.CssSelector("#flash"));

            return elements.Count > 0 && elements[0].Displayed
                ? elements[0]
                : null;
        });

        Assert.Contains(
            "You logged into a secure area!",
            flashMessage.Text);

    }
    /// <summary>
    /// Перевіряє наявність динамічно завантаженого контенту
    /// на сторінці.
    /// </summary>
    [Fact]
    public void DynamicContent_PageContainsDynamicElements()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/dynamic_content");

        var wait = new WebDriverWait(
            _driver,
            TimeSpan.FromSeconds(10));

        // Act
        var contentElements = wait.Until(driver =>
        {
            var elements = driver.FindElements(
                By.XPath(
                    "//div[@id='content']//div[contains(@class,'large-10')]"));

            return elements.Count >= 3 ? elements : null;
        });

        // Assert
        Assert.NotEmpty(contentElements);
        Assert.True(
            contentElements.All(element =>
                !string.IsNullOrWhiteSpace(element.Text)));
    }
    /// <summary>
    /// Перевіряє наявність основних елементів меню
    /// на сторінці Disappearing Elements.
    /// </summary>
    [Fact]
    public void DisappearingElements_MenuContainsExpectedLinks()
    {
        // Arrange
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/disappearing_elements");

        // Act
        var menuLinks = _driver.FindElements(
            By.CssSelector("#content ul li a"));

        var linkTexts = menuLinks
            .Select(link => link.Text)
            .ToList();

        // Assert
        Assert.Contains("Home", linkTexts);
        Assert.Contains("About", linkTexts);
        Assert.Contains("Contact Us", linkTexts);
    }
    /// <summary>
    /// Перевіряє появу додаткової інформації
    /// після наведення курсора на зображення.
    /// </summary>
    /// <summary>
    /// Перевіряє появу інформації після наведення курсора
    /// на зображення користувача.
    /// </summary>
    [Fact]
    public void Hover_UserImage_ShowsAdditionalInformation()
    {
        _driver.Navigate().GoToUrl(
            "https://the-internet.herokuapp.com/hovers");

        var figure = _driver.FindElement(
            By.CssSelector(".figure"));

        var actions = new OpenQA.Selenium.Interactions.Actions(
            _driver);

        actions.MoveToElement(figure).Perform();

        var wait = new WebDriverWait(
            _driver,
            TimeSpan.FromSeconds(5));

        var caption = wait.Until(driver =>
        {
            var element = figure.FindElement(
                By.CssSelector(".figcaption"));

            return element.Displayed ? element : null;
        });

        Assert.True(caption.Displayed);
        Assert.Contains("name:", caption.Text);
    }
}

