using Microsoft.AspNetCore.Mvc;
using Microsoft.EntityFrameworkCore;
using Activity5.Data;
using Activity5.Models;
using Activity5.Models.Entities;

namespace Activity5.Controllers
{
    public class BlogsController : Controller
    {
        private readonly ApplicationDBContext dbContext;

        public BlogsController(ApplicationDBContext dbContext)
        {
            this.dbContext = dbContext;
        }

        [HttpGet]
        public async Task<IActionResult> Index()
        {
            return View();
        }

        [HttpPost]
        public async Task<IActionResult> Add(AddBlogPostViewModel viewModel)
        {
            var blogPost = new BlogPost
            {
                Id = Guid.NewGuid(),
                Title = viewModel.Title,
                Content = viewModel.Content,
                Genre = viewModel.Genre,
                Author = viewModel.Author
            };

            await dbContext.BlogPosts.AddAsync(blogPost);
            await dbContext.SaveChangesAsync();

            return RedirectToAction("Index");
        }

        [HttpGet]
        public async Task<IActionResult> List()
        {
            var posts = await dbContext.BlogPosts.ToListAsync();

            return View(posts);
        }

        [HttpGet]
        public async Task<IActionResult> Edit(Guid id)
        {
            var post = await dbContext.BlogPosts.FindAsync(id);
            if (post == null) return NotFound();

            return View(post);
        }

        [HttpPost]
        public async Task<IActionResult> Edit(BlogPost viewModel)
        {
            var post = await dbContext.BlogPosts.FindAsync(viewModel.Id);
            if (post != null)
            {
                post.Title = viewModel.Title;
                post.Content = viewModel.Content;
                post.Genre = viewModel.Genre;
                post.Author = viewModel.Author;

                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("List");
        }

        [HttpPost]
        public async Task<IActionResult> Delete(Guid id)
        {
            var post = await dbContext.BlogPosts.FindAsync(id);
            if (post != null)
            {
                dbContext.BlogPosts.Remove(post);
                await dbContext.SaveChangesAsync();
            }
            return RedirectToAction("List");
        }
    }
}
