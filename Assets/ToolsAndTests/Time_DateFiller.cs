using UnityEngine;
using TMPro;
using System;
using System.Collections.Generic;
using System.Globalization;
using System.Collections;

public class Time_DateFiller : MonoBehaviour
{
    // Time Dropdowns
    public TMP_Dropdown hoursDropdown, hoursDropdown1;
    public TMP_Dropdown minutesDropdown, minutesDropdown1;
    public TMP_Dropdown amPmDropdown, amPmDropdown1;

    // Date Dropdowns
    public TMP_Dropdown daysDropdown, daysDropdown1;
    public TMP_Dropdown monthsDropdown, monthsDropdown1;
    public TMP_Dropdown yearsDropdown, yearsDropdown1;


    private void Start()
    {
        UpdateDateTimeListForNew();
    }

    public void UpdateDateTimeListForNew()
    {
        PopulateHours();
        PopulateMinutes();
        PopulateAmPm();

        PopulateMonths();
        PopulateYears();

        // Add listeners to month and year dropdowns
        monthsDropdown.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });
        yearsDropdown.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });

        monthsDropdown1.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });
        yearsDropdown1.onValueChanged.AddListener(delegate { UpdateDaysDropdown(); });
        // Populate days after months and years are populated
        UpdateDaysDropdown();
    }
  

    public void SetDateTime_Fixture(string _date, string _time)
    {
        SetDate(_date);
        SetTime(_time);
    }
    void SetDate(string dateString)
    {
        
        DateTime inputDate;
        if (!DateTime.TryParseExact(dateString, "dd/MM/yyyy", CultureInfo.InvariantCulture, DateTimeStyles.None, out inputDate))
        {
            Debug.LogError("Invalid date format. Please use 'dd/MM/yyyy'.");
            return;
        }

       
     //   DateTime today = DateTime.Now.Date;

        //if (inputDate >= today)
       // {
            PopulateDropdownsForDate(inputDate);
     //   }
      //  else
        //{
        //    PopulateDropdownsForDate(today);
       // }
    }

    void PopulateDropdownsForDate(DateTime date)
    {
        // Populate months and years
        PopulateMonths();
        PopulateYears();
        UpdateDaysDropdown();

        StartCoroutine(SelectTimeDate(date));
        // Select the specific month and year in the dropdowns
        // monthsDropdown.value = monthsDropdown.options.FindIndex(option => option.text == date.Month.ToString("D2"));
        
    }
    IEnumerator SelectTimeDate(DateTime date)
    {
        yield return new WaitForSeconds(.5f);
        string month;
        if (date.Month < 10)
        {
            month = "0" + date.Month;
        }
        else
            month = date.Month + "";



        int optionIndex = monthsDropdown.options.FindIndex(option => option.text == month);
        int optionIndex1 = monthsDropdown1.options.FindIndex(option => option.text == month);
        if (optionIndex != -1)
        {
            // Option exists, select it
            monthsDropdown.value = optionIndex;
        }
        if (optionIndex1 != -1)
        {
            // Option exists, select it
            monthsDropdown1.value = optionIndex1;
        }
        //  yearsDropdown.value = yearsDropdown.options.FindIndex(option => option.text == date.Year.ToString());

        optionIndex = yearsDropdown.options.FindIndex(option => option.text == date.Year.ToString());
        optionIndex1 = yearsDropdown1.options.FindIndex(option => option.text == date.Year.ToString());

        if (optionIndex != -1)
        {
            // Option exists, select it
            yearsDropdown.value = optionIndex;
        }
        if (optionIndex1 != -1)
        {
            // Option exists, select it
            yearsDropdown1.value = optionIndex1;
        }

        // Update days dropdown based on the selected month and year
        UpdateDaysDropdown();

        // Select the specific day in the dropdown
        // daysDropdown.value = daysDropdown.options.FindIndex(option => option.text == date.Day.ToString("D2"));

        string day;
        if (date.Day < 10)
        {
            day = "0" + date.Day;
        }
        else
            day = date.Day + "";

        Debug.Log(day);

        optionIndex = daysDropdown.options.FindIndex(option => option.text == day);
        optionIndex1 = daysDropdown1.options.FindIndex(option => option.text == day);

        if (optionIndex != -1)
        {
            // Option exists, select it
            daysDropdown.value = optionIndex;
        }
        if (optionIndex1 != -1)
        {
            // Option exists, select it
            daysDropdown1.value = optionIndex1;
        }
    }

    void SetTime(string timeString)
    {
        DateTime inputTime;
        if (!DateTime.TryParseExact(timeString, "hh:mm tt", null, System.Globalization.DateTimeStyles.None, out inputTime))
        {
            Debug.LogError("Invalid time format. Please use 'HH:MM AM/PM'.");
            return;
        }

        // Populate hours, minutes, and AM/PM
        PopulateHours();
        PopulateMinutes();
        PopulateAmPm();

        StartCoroutine(setTimeWait( inputTime));

        
    }
    IEnumerator setTimeWait(DateTime inputTime)
    {
        yield return new WaitForSeconds(0.2f);
        // Select the specific hour, minute, and AM/PM in the dropdowns
        hoursDropdown.value = hoursDropdown.options.FindIndex(option => option.text == inputTime.ToString("hh"));
        minutesDropdown.value = minutesDropdown.options.FindIndex(option => option.text == inputTime.ToString("mm"));
        amPmDropdown.value = amPmDropdown.options.FindIndex(option => option.text == inputTime.ToString("tt"));

        hoursDropdown1.value = hoursDropdown1.options.FindIndex(option => option.text == inputTime.ToString("hh"));
        minutesDropdown1.value = minutesDropdown1.options.FindIndex(option => option.text == inputTime.ToString("mm"));
        amPmDropdown1.value = amPmDropdown1.options.FindIndex(option => option.text == inputTime.ToString("tt"));

    }
    void PopulateHours()
    {
        List<string> hoursOptions = new List<string>();
        for (int i = 1; i <= 12; i++)
        {
            hoursOptions.Add(i.ToString("D2"));
        }
        List<string> hoursOptions1 = new List<string>();
        for (int i = 1; i <= 12; i++)
        {
            hoursOptions1.Add(i.ToString("D2"));
        }
        if (hoursDropdown != null)
        {
            hoursDropdown.ClearOptions();
            hoursDropdown.AddOptions(hoursOptions);
        }
        if (hoursDropdown1 != null)
        {
            hoursDropdown1.ClearOptions();
            hoursDropdown1.AddOptions(hoursOptions1);
        }
    }

    void PopulateMinutes()
    {
        List<string> minutesOptions = new List<string>();
        for (int i = 0; i < 60; i++)
        {
            minutesOptions.Add(i.ToString("D2"));
        }
        if (minutesDropdown != null)
        {
            minutesDropdown.ClearOptions();
            minutesDropdown.AddOptions(minutesOptions);
        }

        List<string> minutesOptions1 = new List<string>();
        for (int i = 0; i < 60; i++)
        {
            minutesOptions1.Add(i.ToString("D2"));
        }
        if (minutesDropdown1 != null)
        {
            minutesDropdown1.ClearOptions();
            minutesDropdown1.AddOptions(minutesOptions1);
        }
    }

    void PopulateAmPm()
    {
        List<string> amPmOptions = new List<string> { "AM", "PM" };
        if (amPmDropdown != null)
        {
            amPmDropdown.ClearOptions();
            amPmDropdown.AddOptions(amPmOptions);
        }

        List<string> amPmOptions1 = new List<string> { "AM", "PM" };
        if (amPmDropdown1 != null)
        {
            amPmDropdown1.ClearOptions();
            amPmDropdown1.AddOptions(amPmOptions1);
        }
    }

    void PopulateMonths()
    {
        List<string> monthsOptions = new List<string>();
        int currentMonth = DateTime.Now.Month;

        for (int i = currentMonth; i <= 12; i++)
        {
            monthsOptions.Add(i.ToString("D2"));
        }
        if (monthsDropdown != null)
        {
            monthsDropdown.ClearOptions();
            monthsDropdown.AddOptions(monthsOptions);
        }

        List<string> monthsOptions1 = new List<string>();
        int currentMonth1 = DateTime.Now.Month;

        for (int i = currentMonth1; i <= 12; i++)
        {
            monthsOptions1.Add(i.ToString("D2"));
        }
        if (monthsDropdown1 != null)
        {
            monthsDropdown1.ClearOptions();
            monthsDropdown1.AddOptions(monthsOptions1);
        }
    }

    void PopulateYears()
    {
        List<string> yearsOptions = new List<string>();
        int currentYear = DateTime.Now.Year;

        yearsOptions.Add(currentYear.ToString());
        yearsOptions.Add((currentYear + 1).ToString());
        if (yearsDropdown != null)
        {
            yearsDropdown.ClearOptions();
            yearsDropdown.AddOptions(yearsOptions);
        }
        List<string> yearsOptions1 = new List<string>();
        int currentYear1 = DateTime.Now.Year;

        yearsOptions1.Add(currentYear1.ToString());
        yearsOptions1.Add((currentYear1 + 1).ToString());
        if (yearsDropdown1 != null)
        {
            yearsDropdown1.ClearOptions();
            yearsDropdown1.AddOptions(yearsOptions1);
        }
    }

   public void UpdateDaysDropdown()
    {
        int selectedMonth = int.Parse(monthsDropdown.options[monthsDropdown.value].text);
        int selectedYear = int.Parse(yearsDropdown.options[yearsDropdown.value].text);

        int daysInMonth = DateTime.DaysInMonth(selectedYear, selectedMonth);

        int selectedMonth1 = int.Parse(monthsDropdown1.options[monthsDropdown1.value].text);
        int selectedYear1 = int.Parse(yearsDropdown1.options[yearsDropdown1.value].text);

        int daysInMonth1 = DateTime.DaysInMonth(selectedYear1, selectedMonth1);

        List<string> daysOptions = new List<string>();
        int currentDay = DateTime.Now.Day;

        // Populate days based on current month and year
        int startDay = (selectedMonth == DateTime.Now.Month && selectedYear == DateTime.Now.Year) ? currentDay : 1;

        List<string> daysOptions1 = new List<string>();
        int currentDay1 = DateTime.Now.Day;

        // Populate days based on current month and year
        int startDay1 = (selectedMonth1 == DateTime.Now.Month && selectedYear1 == DateTime.Now.Year) ? currentDay1 : 1;

        for (int i = startDay; i <= daysInMonth; i++)
        {
            daysOptions.Add(i.ToString("D2"));
        }
        for (int i = startDay1; i <= daysInMonth1; i++)
        {
            daysOptions1.Add(i.ToString("D2"));
        }
        if (daysDropdown != null)
        {
            daysDropdown.ClearOptions();
            daysDropdown.AddOptions(daysOptions);
        }
        if (daysDropdown1 != null)
        {
            daysDropdown1.ClearOptions();
            daysDropdown1.AddOptions(daysOptions1);
        }
    }

    public string GetSelectedDate()
    {
        string selectedDate = daysDropdown.options[daysDropdown.value].text + "/" + monthsDropdown.options[monthsDropdown.value].text + "/" + yearsDropdown.options[yearsDropdown.value].text;
        return selectedDate;
    }
    public string GetSelectedTime()
    {
        string selectedTime = hoursDropdown.options[hoursDropdown.value].text + ":" + minutesDropdown.options[minutesDropdown.value].text + " " + amPmDropdown.options[amPmDropdown.value].text;
        return selectedTime;
    }
    public string GetSelectedDate2()
    {
        string selectedDate1 = daysDropdown1.options[daysDropdown1.value].text + "/" + monthsDropdown1.options[monthsDropdown1.value].text + "/" + yearsDropdown1.options[yearsDropdown1.value].text;
        return selectedDate1;
    }
    public string GetSelectedTime2()
    {
        string selectedTime1 = hoursDropdown1.options[hoursDropdown1.value].text + ":" + minutesDropdown1.options[minutesDropdown1.value].text + " " + amPmDropdown1.options[amPmDropdown1.value].text;
        return selectedTime1;
    }
}
