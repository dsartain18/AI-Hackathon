import { execSync } from 'child_process';
import fs from 'fs';
import path from 'path';
import { fileURLToPath } from 'url';

const __filename = fileURLToPath(import.meta.url);
const __dirname = path.dirname(__filename);

const certDir = path.join(__dirname, 'certs');

// Create certs directory if it doesn't exist
if (!fs.existsSync(certDir)) {
  fs.mkdirSync(certDir, { recursive: true });
  console.log('Created certs directory');
}

const keyPath = path.join(certDir, 'localhost-key.pem');
const certPath = path.join(certDir, 'localhost-cert.pem');

// Check if certificates already exist
if (fs.existsSync(keyPath) && fs.existsSync(certPath)) {
  console.log('Certificates already exist. Skipping generation.');
  process.exit(0);
}

console.log('Generating self-signed SSL certificate...');

try {
  // Generate private key and certificate using OpenSSL
  execSync(
    `openssl req -x509 -newkey rsa:2048 -nodes -sha256 -subj "/CN=localhost" ` +
    `-keyout "${keyPath}" -out "${certPath}" -days 365`,
    { stdio: 'inherit' }
  );
  
  console.log('✓ SSL certificate generated successfully!');
  console.log(`  Key: ${keyPath}`);
  console.log(`  Certificate: ${certPath}`);
} catch (error) {
  console.error('Failed to generate certificates. Make sure OpenSSL is installed.');
  console.error('You can install OpenSSL or use Git Bash which includes OpenSSL.');
  process.exit(1);
}
