# HTML Serializer 

A modern C# HTML parser and DOM query engine that fetches HTML from web URLs, parses it into a tree structure, and allows querying elements using CSS selectors.

## 📋 Overview

This project implements a complete HTML parsing solution with the following capabilities:
- Fetches HTML content from HTTP URLs asynchronously
- Tokenizes and parses HTML into a tree structure
- Validates HTML tags and void tags using JSON configuration
- Queries the DOM tree using CSS selector syntax
- Provides traversal methods for ancestors and descendants

## 🏗️ Project Structure

### Core Components

#### 1. **Program.cs**
The main entry point that demonstrates the library's usage:
- Loads HTML from a live web URL (e.g., `https://learn.malkabruk.co.il`)
- Tokenizes the HTML using regex patterns
- Builds an HTML tree structure
- Executes a CSS selector query
- Reports the number of matching elements

#### 2. **HtmlElement.cs**
Represents a single HTML element in the DOM tree:
- **Properties:**
  - `Id`: Element ID attribute
  - `Name`: Tag name (div, p, span, etc.)
  - `Classes`: List of CSS classes
  - `Attributes`: Dictionary of all HTML attributes
  - `Parent`: Reference to parent element
  - `Children`: List of child elements
  - `InnerHtml`: Text content of the element
- **Methods:**
  - `Descendants()`: Returns all elements in the subtree (breadth-first)
  - `Ancestors()`: Returns all parent elements up to root

#### 3. **HtmlTreeBuilder.cs**
Constructs the HTML DOM tree from tokenized HTML:
- **Features:**
  - Regex-based attribute parsing (`name="value"`)
  - Validates tags against whitelist
  - Handles self-closing and void tags (br, img, hr, etc.)
  - Maintains proper nesting with a stack-based approach
  - Safely handles malformed HTML (closing tags mismatches)
- **Key Methods:**
  - `BuildTree(List<string> tokens)`: Builds the tree from HTML tokens
  - `ParseAttributes(string part, HtmlElement elem)`: Extracts attributes from tag

#### 4. **Selector.cs**
Parses and represents CSS selector queries:
- **Properties:**
  - `TagName`: Element tag name filter
  - `Id`: Element ID filter
  - `Classes`: List of CSS classes to match
  - `Parent`/`Child`: Chain selectors for descendant matching
- **Key Methods:**
  - `Parse(string query)`: Parses CSS selector string (e.g., "div .example #header")
  - Supports tag names, IDs (`#`), and classes (`.`)

#### 5. **HtmlQueryExtensions.cs**
Provides query functionality on the DOM tree:
- **Methods:**
  - `Find(HtmlElement root, Selector selector)`: Recursively searches tree for matching elements
  - `Match(HtmlElement e, Selector s)`: Tests if element matches selector criteria
- Uses hash set to avoid duplicate results

#### 6. **HtmlHelper.cs**
Singleton utility class for HTML validation:
- Loads valid HTML tags from `HtmlTags.json`
- Loads void/self-closing tags from `HtmlVoidTags.json`
- **Methods:**
  - `IsTag(string tag)`: Validates if tag is valid HTML
  - `IsVoidTag(string tag)`: Checks if tag is self-closing

### Configuration Files

#### **HtmlTags.json**
Contains whitelist of all valid HTML tags (div, p, span, a, etc.)

#### **HtmlVoidTags.json**
Contains void/self-closing tags that don't have closing tags (br, img, hr, input, etc.)

## 🚀 Quick Start

### Prerequisites
- .NET 8.0 or higher
- Visual Studio 2022 or VS Code

### Running the Project

```bash
# Clone or navigate to the project directory
cd "html serializer-practicod-2"

# Run the application
dotnet run
```

### Example Output
```
Found 5 elements ✅
```

## 📝 Usage Example

### Basic Usage

```csharp
using html_serializer_practicod_2;

// Load HTML from URL
using HttpClient client = new HttpClient();
var response = await client.GetAsync("https://example.com");
var html = await response.Content.ReadAsStringAsync();

// Tokenize HTML
var tokens = Regex.Split(html, @"(<[^>]+>)")
    .Where(t => !string.IsNullOrWhiteSpace(t))
    .ToList();

// Build DOM tree
var treeBuilder = new HtmlTreeBuilder();
var root = treeBuilder.BuildTree(tokens);

// Query using CSS selectors
var selector = Selector.Parse("div.container #header");
var results = root.Find(selector);

foreach (var element in results)
{
    Console.WriteLine($"Found: {element.Name} with id='{element.Id}'");
}
```

### Supported Selector Syntax

- **Tag**: `div`, `p`, `span`
- **ID**: `#myId` (single element)
- **Class**: `.myClass` (can combine multiple: `.class1.class2`)
- **Descendant**: `div .nested` (space-separated)
- **Complex**: `div.container #header .title`

## 🏛️ Architecture

### Design Patterns Used

1. **Singleton Pattern** (HtmlHelper)
   - Loads tag configuration once during app startup
   - Reused across the application

2. **Recursive Search** (HtmlQueryExtensions)
   - Recursive function to traverse and match selectors
   - Supports arbitrary depth and descendant relationships

3. **Stack-Based Parsing** (HtmlTreeBuilder)
   - Uses stack to maintain open elements
   - Handles proper nesting and tag closure

### Data Flow

```
URL → HttpClient → HTML String 
  → Regex Tokenization 
  → HtmlTreeBuilder 
  → HtmlElement Tree 
  → Selector.Parse 
  → Find (Recursive Search) 
  → Results
```

## 🔍 Key Features

✅ **Asynchronous HTTP Loading** - Non-blocking web requests  
✅ **Robust Parsing** - Handles malformed HTML gracefully  
✅ **CSS Selector Support** - Query with familiar selector syntax  
✅ **Tree Traversal** - Ancestors and descendants navigation  
✅ **Tag Validation** - Whitelist-based tag validation  
✅ **Attribute Extraction** - Parses id, class, and custom attributes  
✅ **Self-Closing Tags** - Recognizes void elements  

## 📊 Class Diagram

```
HtmlElement
├── Name (string)
├── Id (string)
├── Classes (List<string>)
├── Attributes (Dictionary)
├── Parent (HtmlElement)
├── Children (List<HtmlElement>)
├── InnerHtml (string)
├── Descendants() → IEnumerable
└── Ancestors() → IEnumerable

Selector
├── TagName (string)
├── Id (string)
├── Classes (List<string>)
├── Parent (Selector)
├── Child (Selector)
└── Parse(string) → Selector

HtmlTreeBuilder
└── BuildTree(tokens) → HtmlElement

HtmlQueryExtensions
└── Find(root, selector) → IEnumerable<HtmlElement>

HtmlHelper (Singleton)
├── HtmlTags (string[])
├── HtmlVoidTags (string[])
├── IsTag(tag) → bool
└── IsVoidTag(tag) → bool
```

## 🛠️ Technical Details

### HTML Tokenization
Uses regex pattern `(<[^>]+>)` to split HTML into:
- Opening tags: `<div class="container">`
- Closing tags: `</div>`
- Text content: `Hello World`

### Attribute Parsing
Regex pattern: `(\w+)\s*=\s*"([^"]*)"`
- Matches: `name="value"`
- Captures: name and value separately

### Selector Matching
1. Splits selector by spaces for descendant relationships
2. For each level, parses tag, ID, and classes
3. Recursively searches tree for matching paths
4. Uses HashSet to prevent duplicate results

## 🎯 Use Cases

- **Web Scraping** - Extract data from HTML pages
- **DOM Manipulation** - Find and analyze HTML elements
- **Testing** - Validate HTML structure and content
- **Analytics** - Analyze website structure and elements
- **Data Extraction** - Query specific elements from web content

## 📦 Dependencies

- **System.Text.RegularExpressions** - Built-in for regex tokenization
- **System.Text.Json** - For JSON configuration file parsing
- **Standard .NET Library** - Collections, LINQ, async/await

## ⚠️ Limitations

- Only supports basic CSS selector syntax (no pseudo-classes, pseudo-elements)
- HTML comments are not preserved
- JavaScript/CSS within HTML is not processed
- XPath queries not supported
- No CSS specificity calculation

## 🔄 Error Handling

- Mismatched closing tags are safely ignored
- Invalid tags are skipped
- HTTP errors raise exceptions (can be caught and handled)
- Missing JSON configuration files will throw exceptions

## 📚 References

- [HTML Specification](https://html.spec.whatwg.org/)
- [CSS Selectors W3C](https://www.w3.org/TR/selectors-3/)
- [.NET 8 Documentation](https://docs.microsoft.com/en-us/dotnet/)

## 📄 License

This is an educational project created as part of Practicod course.

## 👨‍💻 Author

Shoshana Fruchter

---

**Last Updated**: May 2026  
**Project Type**: Educational - HTML Parser Implementation  
**Language**: C#  
**Framework**: .NET 8.0
