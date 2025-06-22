# APA 7 Citation Generator for Microsoft Word

A Microsoft Word add-in that helps you automatically generate and insert APA 7th edition citations based on document content similarity analysis.

## Features

- **Document Analysis**: Scans your Word document for content that may need citations
- **Similarity Detection**: Identifies text that may require attribution
- **APA 7 Compliance**: Generates properly formatted APA 7th edition citations
- **User Review**: Allows you to review and edit citations before insertion
- **Reference Management**: Automatically creates and updates a reference list

## Prerequisites

- [Node.js](https://nodejs.org/) (v14 or later)
- [npm](https://www.npmjs.com/) (comes with Node.js)
- Microsoft Word 2016 or later (Windows or Mac)

## Installation

1. **Clone the repository**
   ```bash
   git clone https://github.com/yourusername/apa-citation-addin.git
   cd apa-citation-addin
   ```

2. **Install dependencies**
   ```bash
   npm install
   ```

3. **Build the project**
   ```bash
   npm run build
   ```

4. **Start the development server**
   ```bash
   npm start
   ```

5. **Sideload the add-in in Microsoft Word**
   - Open Microsoft Word
   - Go to the "Insert" tab
   - Click on "Get Add-ins"
   - Select "Manage My Add-ins" and then "Upload My Add-in"
   - Browse and select the `manifest.xml` file from the project root
   - Click "OK" to install

## Usage

1. Open a Word document where you want to check for citations
2. Click on the "APA Citation" button in the Home tab
3. Click "Analyze Document" to scan the content
4. Review the suggested citations
5. Select the citations you want to insert
6. Click "Insert Selected Citations" to add them to your document

## Development

### Project Structure

- `src/` - Source code
  - `taskpane/` - Task pane UI components
    - `taskpane.html` - Main HTML for the task pane
    - `taskpane.css` - Styles for the task pane
    - `taskpane.js` - Main JavaScript for the task pane
- `assets/` - Static assets (images, etc.)
- `manifest.xml` - Add-in manifest file
- `webpack.config.js` - Webpack configuration
- `package.json` - Project configuration and dependencies

### Available Scripts

- `npm start` - Start the development server
- `npm run build` - Build the project for production
- `npm run validate` - Validate the manifest file

## License

This project is licensed under the MIT License - see the [LICENSE](LICENSE) file for details.

## Acknowledgments

- [Microsoft Office Add-ins documentation](https://docs.microsoft.com/en-us/office/dev/add-ins/)
- [Citation.js](https://citation.js.org/) - For citation formatting
- [Bootstrap](https://getbootstrap.com/) - For UI components
