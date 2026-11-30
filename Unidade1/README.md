# Atividades 1

- WebGL  
   OnEdit.org
- WebGLStudio (https://webglstudio.org)  
- ThreeJS (https://threejs.org)  

[Slides.pdf](./WebGL-WebGLStudio-ThreeJS-FURB.pdf)  

# Laboratório WebGL / WebglStudio / Three.js

Tres exemplos simples de um cubo texturizado com a logo da FURB, um em WebGL puro, outro com Three.js e outro usando OnEdit.

## Como rodar os exemplos locais

Os dois arquivos precisam ser abertos por um servidor local (não funcionam com duplo clique / `file://`, pois o navegador bloqueia texturas e módulos ES nesse modo).

1. Abra um terminal nesta pasta.
2. Suba um servidor simples:
   ```bash
   python3 -m http.server 8000
   ```
3. Acesse no navegador:
   - WebGL puro: http://localhost:8000/webgl-puro.html
   - Three.js: http://localhost:8000/threejs.html

Para parar o servidor, use `Ctrl+C` no terminal.

## Como subir a cena no onedit.org

O arquivo `cubo-furb.scene.json` é a cena exportada para uso no editor [onedit.org](https://www.onedit.org/editor/).

1. Acesse https://www.onedit.org/editor/
2. Procure no menu superior (geralmente **File**) por uma opção como **Open**, **Import** ou **Load Scene** — ou simplesmente arraste o arquivo `cubo-furb.scene.json` para dentro da janela do editor.
3. Selecione o arquivo `cubo-furb.scene.json` desta pasta.
4. A cena com o cubo deve carregar no editor.

> Obs.: os rótulos exatos do menu podem variar conforme a versão do editor — se não encontrar "Import"/"Open", procure por um ícone de pasta ou área de drag-and-drop na tela inicial.
