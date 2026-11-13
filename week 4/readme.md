## screenshot 1
## Variable declaration.

Description: This line declares variables of type double (hour_worked, payrate, and grosspay) which will be used to store decimal numbers for hours worked, hourly rate, and the calculated gross pay.


![alt text](<screenshot/creating variable.png>)

## screenshot 2
 Input validation and calculation.Description:It uses double.TryParse() to verify that the user inputs in the text boxes are valid numbers, preventing runtime application crashes.   It also checks whether hour_worked and payrate are greater than zero (> 0).   If the inputs are valid, it calculates the gross pay (grosspay = hour_worked * payrate) and displays it as formatted currency ("c").   If invalid data or non-positive numbers are provided, warning messages (MessageBox.Show) are displayed to the user.


 ![alt text](screenshot/validation.png)

 ## screenshot 3
 Clearing input fields.
Description: This code clears out all the text inside the input boxes (textHourworked and textPeyrate) and resets the result label (lblcalculate) to prepare the interface for a new calculation.

![alt text](screenshot/clearing.png)

## screenshot 4
Closing the application.
Description: This code snippet uses the Application.Exit(); method to safely close and terminate the Windows Forms application when the user clicks the exit button.


![alt text](<screenshot/close the appliction.png>)

## END