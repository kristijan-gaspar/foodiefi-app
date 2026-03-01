import css from '@features/layout/layout.module.css'
import Header from "@features/layout/header.jsx";
import Menu from "@features/layout/menu.jsx";
import Footer from "@features/layout/footer.jsx";

const Layout = ({children}) => {
  return (
    <>
      <Header/>
      <Menu/>
      <main className={css.content}>
        {children}
      </main>
      <Footer />
    </>
  )
}

export default Layout
