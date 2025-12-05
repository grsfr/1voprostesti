using System;
using System.Collections.Generic;
using System.Linq;
using System.Text.RegularExpressions;
using Xunit;

namespace MathAndStringTests
{
    // КЛАССЫ ДЛЯ РЕАЛИЗАЦИИ ФУНКЦИОНАЛЬНОСТИ

    /// Класс для работы со строками
    public class StringOperations
    {

        public string ToLowerCase(string str) => str.ToLower();

        // ТЕСТЫ: РАБОТА СО СТРОКАМИ

        public class StringOperationsTests
        {
            private readonly StringOperations _stringOps = new StringOperations();

            // ЗАДАНИЕ 3: Нижний регистр 
            [Fact]
            public void Test03_LowerCase()
            {
                // Arrange
                string input = "HELLO WORLD";
                string expected = "hello world";

                // Act
                string result = _stringOps.ToLowerCase(input);

                // Assert
                Assert.Equal(expected, result);
            }
        }
    }
}

  