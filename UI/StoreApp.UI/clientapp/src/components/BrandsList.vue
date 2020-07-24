<template>
  <div>
    <v-data-table
      height="600px"
      :headers="headers"
      :items="brands"
      :options.sync="options"
      :loading="loading"
      sort-by="id"
      class="elevation-1"
    >
      <template v-slot:item.name="{ item }">
        <router-link :to="{ name: 'brandEdit', params: { id: item.id } }">{{
          item.name
        }}</router-link>
      </template>
      <template v-slot:item.actions="{ item }">
        <v-icon @click="deleteBrand(item)">
          mdi-delete
        </v-icon>
      </template>
      <template v-slot:top>
        <v-toolbar flat>
          <v-toolbar-title>Brand list</v-toolbar-title>
          <v-divider class="mx-4" inset vertical></v-divider>
          <v-spacer></v-spacer>
          <v-btn color="primary" dark class="mb-2" @click="createBrand"
            >Create</v-btn
          >
        </v-toolbar>
      </template>
    </v-data-table>
  </div>
</template>
<script>
export default {
  name: "Home",
  data() {
    return {
      brands: [],
      loading: true,
      options: {},
      headers: [
        {
          text: "Brand Id",
          align: "start",
          value: "id",
        },
        { text: "Brand Name", value: "name", width: "350px" },
        { text: "Sum of inventory by brand", value: "quantity" },
        { text: "Actions", value: "actions", sortable: false },
      ],
    };
  },
  watch: {
    options: {
      handler() {
        this.getBrandsFromServer();
      },
      deep: true,
    },
  },
  mounted() {
    this.getBrandsFromServer();
  },
  methods: {
    getBrandsFromServer() {
      this.loading = true;
      this.$http.get("api/brands").then((response) => {
        this.brands = response.data;
        this.loading = false;
      });
    },
    deleteBrand(item) {
      confirm("Are you sure you want to delete this item?") &&
        this.$http.delete("api/brands/" + item.id).then(() => {
          this.getBrandsFromServer();
        });
    },
    createBrand() {
      this.$router.push({ name: "brandCreate" });
    },
  },
};
</script>

<style scoped></style>
