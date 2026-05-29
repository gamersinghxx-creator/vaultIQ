const fs = require('fs');
const path = require('path');

function addOnPush(dir) {
  const files = fs.readdirSync(dir);
  for (const file of files) {
    const fullPath = path.join(dir, file);
    if (fs.statSync(fullPath).isDirectory()) {
      addOnPush(fullPath);
    } else if (fullPath.endsWith('.component.ts') && !fullPath.includes('dashboard')) {
      let content = fs.readFileSync(fullPath, 'utf8');
      if (!content.includes('ChangeDetectionStrategy.OnPush')) {
        content = content.replace(/import { Component(.*?) } from '@angular\/core';/, 'import { Component$1, ChangeDetectionStrategy } from \'@angular/core\';');
        content = content.replace(/(@Component\({[\s\S]*?)(templateUrl|template)/, '$1changeDetection: ChangeDetectionStrategy.OnPush,\n  $2');
        fs.writeFileSync(fullPath, content);
        console.log('Updated ' + fullPath);
      }
    }
  }
}

addOnPush('d:/MYPROJECTS/VaultIQ/Frontend/VaultIQ-UI/src/app');
