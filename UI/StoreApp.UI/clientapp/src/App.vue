<template>
  <v-app>
    <div class="cover-container d-flex h-100 p-3 mx-auto flex-column">
      <header class="masthead mb-auto">
        <div class="inner">
          <h3 class="masthead-brand">Demo for GlobalLogic</h3>
          <nav class="nav nav-masthead justify-content-center">
            <router-link class="nav-link active" to="/">Brands</router-link>
          </nav>
        </div>
      </header>
      <router-view></router-view>
      <footer class="mastfoot mt-auto">
        <div class="inner">
          <p>Web api here: <a href="/swagger">Swagger</a>.</p>
        </div>
      </footer>
    </div>
  </v-app>
</template>

<script>
export default {
  name: "app",
};
</script>

<style></style>
