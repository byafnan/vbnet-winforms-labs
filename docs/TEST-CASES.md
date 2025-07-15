# Test cases

Every case below is automated in `tests/ui` (one `Test-<Project>.ps1` per project) and runs with `tests\ui\Run-UiTests.ps1`. Amounts are shown with RM as on a Malaysian region setting; the checks ignore the currency symbol.

Last run: 2025-07-15, Windows 11, Debug build. Result: 68 of 68 passed.

## LoanCalculator (12)

| ID | Input or action | Expected |
|---|---|---|
| LC-01 | Start the app | Message "WELCOME TO LOAN PAYMENT CALCULATOR" |
| LC-02 | Form loads | Date label reads "Today is" with today's date |
| LC-03 | 10000, rate 3.50, term 5, Calculate | Monthly payment RM181.92 |
| LC-04 | Same as LC-03 | Origination fee RM250.00 |
| LC-05 | Term 0.4, Calculate | Message asks for the term in whole years |
| LC-06 | Term 2.5, Calculate | Message asks for the term in whole years |
| LC-07 | Empty amount, Calculate | Invalid-input message |
| LC-08 | Input-box button: 20000, 4.00, 3 | Amount copied back into the form |
| LC-09 | Same as LC-08 | Monthly payment RM590.48 |
| LC-10 | Same as LC-08 | Origination fee RM300.00 |
| LC-11 | Exit | Message "Thank you for using our application" |
| LC-12 | After LC-11 | App has closed |

## GpaCalculator (14)

| ID | Input or action | Expected |
|---|---|---|
| GC-01 | Mark 85 in course 1, Tab out | Grade A |
| GC-02 | Same as GC-01 | Total point 20.00 (4.0 x 5 credits) |
| GC-03 | Mark 47 in course 2, Tab out | Grade D+ (45 to 49.9 band) |
| GC-04 | Same as GC-03 | Total point 7.50 |
| GC-05 | Mark 30 in course 3, Tab out | Grade F |
| GC-06 | Calculate | GPA 1.83 |
| GC-07 | Same as GC-06 | Standing PROBATION |
| GC-08 | Mark 150, Tab out | Message "Mark must be a number from 0 to 100." |
| GC-09 | After GC-08 | Mark box cleared |
| GC-10 | Mark "abc", Tab out | Same message as GC-08 |
| GC-11 | After GC-10 | Mark box cleared |
| GC-12 | Calculate with a mark missing | Message "Enter all three marks first." |
| GC-13 | Clear | All marks, grades, totals, GPA and standing empty |
| GC-14 | Exit | App has closed |

## StationeryStore (14)

| ID | Input or action | Expected |
|---|---|---|
| SS-01 | Add Item "2.50MYR pen" | Store list gains "2.50MYR PEN" |
| SS-02 | Add Item "abc" | Message asks to start the item with its price |
| SS-03 | After SS-02 | Store list unchanged |
| SS-04 | Buy Item with nothing selected | Message "Select an item in the store list first." |
| SS-05 | Select pen, quantity "x" | Message "Quantity must be a whole number above 0." |
| SS-06 | Quantity 2.7 | Same message as SS-05 |
| SS-07 | Quantity 0 | Same message as SS-05 |
| SS-08 | After SS-05 to SS-07 | Nothing bought |
| SS-09 | Quantity 3 | Purchase list shows "2.50MYR PEN" |
| SS-10 | Same as SS-09 | Price column shows 2.50 |
| SS-11 | Same as SS-09 | Quantity column shows 3 |
| SS-12 | Calculate | Total RM7.50 |
| SS-13 | Clear | Purchase, price and quantity lists and the total empty |
| SS-14 | Exit | App has closed |

## StudentSalesArrays (9)

| ID | Input or action | Expected |
|---|---|---|
| SA-01 | Add Student x 10, Display twice | Exactly 10 rows |
| SA-02 | Same as SA-01 | Rows "1: Student1" to "10: Student10" |
| SA-03 | Next | Names form hidden, sales form shown |
| SA-04 | Sales 100, 200, 300 for each of 4 employees, Calculate twice | Header plus 4 rows, no duplicates |
| SA-05 | Same as SA-04 | Employee 1 average RM200.00 |
| SA-06 | Same as SA-04 | Employee 4 average RM200.00 |
| SA-07 | Same as SA-04 | Overall average RM200.00 |
| SA-08 | Previous | Names form shown again |
| SA-09 | Next, then close the sales form | App has closed |

## WeatherFileIO (15)

| ID | Input or action | Expected |
|---|---|---|
| WF-01 | Activity 2, Add with empty fields | Message asks for complete input |
| WF-02 | Wind speed "abc", Add | Message asks for the wind speed in numbers |
| WF-03 | After WF-02 | Wind speed box cleared |
| WF-04 | Add Ipoh 12 and Melaka 8.5 | Two rows listed |
| WF-05 | After WF-04 | Both input boxes cleared |
| WF-06 | Save | Message "2 DATA IS SAVED" |
| WF-07 | After WF-06 | List emptied |
| WF-08 | Save again | Message "Nothing to save. Add some data first." |
| WF-09 | After WF-06 | `weather.txt` has 2 rows |
| WF-10 | Add a row, Clear | List emptied |
| WF-11 | Type in both boxes, Reset | Both boxes empty |
| WF-12 | Open | A Notepad window shows `weather.txt` (new window or new tab) |
| WF-13 | Activity 1, Retrieve twice | Exactly 2 rows |
| WF-14 | Same as WF-13 | Rows "Ipoh : 12" and "Melaka : 8.5" |
| WF-15 | Close the menu form | App has closed |

The test moves any existing `weather.txt` to `weather.txt.bak` first and puts it back afterwards. If a `.bak` is already there from a crashed run, it is kept as the real data.

## SalesReport (4)

| ID | Input or action | Expected |
|---|---|---|
| SR-01 | Retrieve | 9 rows from `Sales.txt` |
| SR-02 | Same as SR-01 | Total RM15,780.00 |
| SR-03 | Same as SR-01 | Average RM1,753.33 |
| SR-04 | Retrieve again | Still 9 rows |
