var builder = WebApplication.CreateBuilder(args);
var app = builder.Build();

//app.MapGet("/", () => "Hello World!");
app.Run(async (HttpContext context) =>
{
    context.Response.Headers["Content-type"] = "text/html";
    if (context.Request.Method == "GET")
    {

        if (!context.Request.Query.ContainsKey("firstnumber"))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("first number is required");
            return;
        }
        string first = context.Request.Query["firstnumber"];

        if (!int.TryParse(first, out int firstnumber))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("invalid first number");
            return;
        }
        


        //second number
        if (!context.Request.Query.ContainsKey("secondnumber"))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("second number is required");
            return;
        }
        string second = context.Request.Query["secondnumber"];

        if (!int.TryParse(second, out int secondnumber))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("invalid input for second number");
            return;
        }

        //operation
        if (!context.Request.Query.ContainsKey("operation"))
        {
            context.Response.StatusCode = 400;
            await context.Response.WriteAsync("enter valid operation");
            return;
        }

        string operation = context.Request.Query["operation"];
        int result;
        switch (operation)
        {
            case "+":
                result = firstnumber + secondnumber; //%2B
                break;

            case "-":
                result = firstnumber - secondnumber;
                break;

            case "*":
                result = firstnumber * secondnumber;
                break;

            case "/":
                if(secondnumber == 0)
                {
                    context.Response.StatusCode = 400;
                    context.Response.WriteAsync("Cannot divide by zero");
                    return;
                }

                result = firstnumber / secondnumber;
                break;
            default:
                context.Response.StatusCode = 400;
                await context.Response.WriteAsync("invalid operation");
                return;
        }
        
        await context.Response.WriteAsync($"The first number is: {firstnumber}<br>");
        await context.Response.WriteAsync($"The second number is: {secondnumber}<br>");
        await context.Response.WriteAsync($"The result is: {result}<br>");


    }
});
       
        
        
        
        
        
        
        
        //enter first number
//        if (context.Request.Query.ContainsKey("firstNumber") && (context.Request.Query.ContainsKey("secondNumber")))
//        {
//            string firstString = context.Request.Query["firstNumber"];
//            string secondString = context.Request.Query["secondNumber"];

//            if (int.TryParse(firstString, out int firstNumber) && (int.TryParse(secondString, out int secondNumber)))

//            {
//                context.Response.StatusCode = 200; // OK
//                await context.Response.WriteAsync($"You entered number: {firstNumber} <br> You entered: {secondNumber}");
//            }

//            else
//            {
//                context.Response.StatusCode = 400; // OK
//                await context.Response.WriteAsync("Bad Request");
//            }

//            string operation = context.Request.Query["operation"];

//            switch (operation)
//                {
//                    case "+" :
//                    await context.Response.WriteAsync($"{firstNumber + secondNumber}");
//                    break;
               
//                case "-":
//                    await context.Response.WriteAsync($"{firstNumber - secondNumber}");
//                    break;

//                case "*":
//                    await context.Response.WriteAsync($"{firstNumber * secondNumber}");
//                    break;

//                deafult:
//                    await context.Response.WriteAsync("Enter valid option");
//                    break;
//            }
        
//    }
//});
app.Run();
