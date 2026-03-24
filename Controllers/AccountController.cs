using Microsoft.AspNetCore.Mvc;
public class AccountController : Controller
{
    private readonly AppDbContext _context;
    public AccountController(AppDbContext context)
    {
        _context = context;
    }
    public IActionResult Register() => View();
    [HttpPost]
    public IActionResult Register(User user)
    {
        if (ModelState.IsValid)
        {
            var existingUser = _context.Users
                .FirstOrDefault(u => u.Username == user.Username);
            if (existingUser != null)
            {
                ModelState.AddModelError("Username", "This username is already registered. Please choose another username.");
                return View(user);
            }
            _context.Users.Add(user);
            _context.SaveChanges();
            return RedirectToAction("Login");
        }
        return View(user);
    }
    public IActionResult Login() => View();
    [HttpPost]
    public IActionResult Login(User model)
    {
        if (!ModelState.IsValid)
        {
            return View(model); // show validation errors
        }
        // Check if the user exists
        var user = _context.Users.FirstOrDefault(u => u.Username == model.Username);
        if (user == null)
        {
            // User not registered
            ViewBag.Error = "User not found. Please register first.";
            return View(model);
        }
        // Check if password matches
        if (user.Password != model.Password)
        {
            ViewBag.Error = "Incorrect password. Please try again.";
            return View(model);
        }
        // User exists and password correct → log in
        HttpContext.Session.SetInt32("UserId", user.Id);
        return RedirectToAction("Index", "Finance", new { login = true });
    }
    public IActionResult Logout()
    {
        HttpContext.Session.Clear();
        return RedirectToAction("Login");
    }
}