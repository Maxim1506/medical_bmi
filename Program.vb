

Sub Main()
        Console.WriteLine("============================================")
        Console.WriteLine("      КАЛЬКУЛЯТОР ИНДЕКСА ХОБЛ (PEF%)")
        Console.WriteLine("============================================")
        Console.WriteLine()

        Dim continueCalculation As Boolean = True

        Do While continueCalculation
            Try
                ' Ввод измеренного PEF
                Console.Write("Введите измеренное значение PEF (л/мин): ")
                Dim measuredPEF As String = Console.ReadLine()

                ' Ввод должного PEF
                Console.Write("Введите должное значение PEF (л/мин): ")
                Dim predictedPEF As String = Console.ReadLine()

                ' Преобразование в числа
                Dim measuredValue As Double = Double.Parse(measuredPEF)
                Dim predictedValue As Double = Double.Parse(predictedPEF)

                ' Проверка на корректность данных
                If measuredValue <= 0 Then
                    Console.WriteLine("Ошибка: измеренное значение должно быть больше 0!")
                    Console.WriteLine()
                    Continue Do
                End If

                If predictedValue <= 0 Then
                    Console.WriteLine("Ошибка: должное значение должно быть больше 0!")
                    Console.WriteLine()
                    Continue Do
                End If

                ' Вычисление PEF%
                Dim pefPercent As Double = (measuredValue / predictedValue) * 100

                ' Определение степени ХОБЛ
                Dim diagnosis As String = ""
                Dim severity As String = ""

                If pefPercent >= 80 Then
                    diagnosis = "НОРМА или ЛЕГКАЯ СТЕПЕНЬ"
                    severity = "GOLD 1"
                ElseIf pefPercent >= 60 Then
                    diagnosis = "СРЕДНЯЯ СТЕПЕНЬ"
                    severity = "GOLD 2"
                ElseIf pefPercent >= 50 Then
                    diagnosis = "ТЯЖЕЛАЯ СТЕПЕНЬ"
                    severity = "GOLD 3"
                Else
                    diagnosis = "КРАЙНЕ ТЯЖЕЛАЯ СТЕПЕНЬ"
                    severity = "GOLD 4"
                End If

                ' Вывод результатов
                Console.WriteLine()
                Console.WriteLine("════════════════ РЕЗУЛЬТАТЫ ════════════════")
                Console.WriteLine("Измеренный PEF: " & measuredValue.ToString("0") & " л/мин")
                Console.WriteLine("Должный PEF:    " & predictedValue.ToString("0") & " л/мин")
                Console.WriteLine("PEF%:           " & pefPercent.ToString("0.0") & "%")
                Console.WriteLine("--------------------------------------------")
                Console.WriteLine("Диагноз:        " & diagnosis)
                Console.WriteLine("Степень:        " & severity)
                Console.WriteLine("════════════════════════════════════════════")

                ' Дополнительная информация
                Console.WriteLine()
                Console.WriteLine("КРИТЕРИИ ОЦЕНКИ:")
                Console.WriteLine("≥ 80%   - Норма или легкая степень (GOLD 1)")
                Console.WriteLine("60-79%  - Средняя степень (GOLD 2)")
                Console.WriteLine("50-59%  - Тяжелая степень (GOLD 3)")
                Console.WriteLine("< 50%   - Крайне тяжелая степень (GOLD 4)")

            Catch ex As FormatException
                Console.WriteLine()
                Console.WriteLine("Ошибка: пожалуйста, введите числовые значения!")
                Console.WriteLine()
            Catch ex As Exception
                Console.WriteLine()
                Console.WriteLine("Произошла ошибка: " & ex.Message)
                Console.WriteLine()
            End Try

            ' Запрос на повторный расчет
            Console.WriteLine()
            Console.Write("Хотите выполнить еще один расчет? (да/нет): ")
            Dim answer As String = Console.ReadLine().ToLower()

            If answer = "да" Or answer = "д" Or answer = "yes" Or answer = "y" Then
                Console.WriteLine()
                Console.WriteLine("--------------------------------------------")
                continueCalculation = True
            Else
                continueCalculation = False
            End If

        Loop

        Console.WriteLine()
        Console.WriteLine("Спасибо за использование программы!")
        Console.WriteLine("Нажмите любую клавишу для выхода...")
        Console.ReadKey()
    End Sub

    ' Дополнительная функция для расчета должного PEF
    Function CalculatePredictedPEF(age As Integer, height As Integer, Optional isMale As Boolean = True) As Double
        ' Формула для расчета должного PEF
        If isMale Then
            Return (height - 100) * 5
        Else
            Return (height - 100) * 4.5
        End If
    End Function
End Module