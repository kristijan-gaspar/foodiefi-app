import {StrictMode} from 'react'
import {createRoot} from 'react-dom/client'
import '@styles/reset.css'
import '@styles/index.css'
import App from './app.jsx'
import store from './store.js'
import {Provider} from 'react-redux'
import {BrowserRouter} from "react-router";
import {handleDarkMode} from "@utils/darkmode.js";

if (globalThis.window !== undefined) {
  handleDarkMode()
}


createRoot(document.querySelector('#ff-root')).render(
  <StrictMode>
    <Provider store={store}>
      <BrowserRouter>
        <App />
      </BrowserRouter>
    </Provider>
  </StrictMode>,
)
